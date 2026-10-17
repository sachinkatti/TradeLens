using System.Net;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using TradeLens.API;
using TradeLens.Application;
using TradeLens.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Logging: console + one file per day (kept for 14 days)
builder.Host.UseSerilog((context, services, config) => config
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/tradelens-.log",
                  rollingInterval: RollingInterval.Day,
                  retainedFileCountLimit: 14));

builder.Services.AddControllers();

// Errors: one consistent JSON response for unhandled exceptions
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Database
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Trades
builder.Services.AddScoped<ITradeRepository, TradeRepository>();
builder.Services.AddScoped<ITradeService, TradeService>();

// Signals
builder.Services.AddScoped<ISignalService, SignalService>();

// NSE end-of-day data (free)
const string browserAgent =
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36";

builder.Services.AddHttpClient<IBhavcopyService, BhavcopyService>(c =>
{
    c.Timeout = TimeSpan.FromSeconds(60);
    c.DefaultRequestHeaders.UserAgent.ParseAdd(browserAgent);
    c.DefaultRequestHeaders.Accept.ParseAdd("text/csv,text/plain,*/*");
    c.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en-US,en;q=0.9");
})
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
    });

builder.Services.AddScoped<ICandleProvider, NseCandleProvider>();

// Chartink list (optional)
builder.Services.AddSingleton(new ChartinkSettings
{
    ScanClause = builder.Configuration["Chartink:ScanClause"] ?? string.Empty
});
builder.Services.AddHttpClient<IChartinkService, ChartinkService>(c =>
        c.DefaultRequestHeaders.UserAgent.ParseAdd(browserAgent))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        UseCookies = true,
        CookieContainer = new CookieContainer()
    });

// CORS
builder.Services.AddCors(o => o.AddPolicy("ui", p =>
    p.WithOrigins("http://localhost:65001", "https://localhost:65001",
                  "http://localhost:5173", "http://localhost:3000")
     .AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddOpenApi();

var app = builder.Build();   // all builder.Services lines must stay above this line

app.UseExceptionHandler();        // must be first, so it catches errors from everything below
app.UseSerilogRequestLogging();   // one clean log line per request

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("ui");
app.UseAuthorization();
app.MapControllers();

app.Run();