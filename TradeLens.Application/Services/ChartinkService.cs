using System.Text.Json;
using System.Text.RegularExpressions;

namespace TradeLens.Application
{
    public class ChartinkSettings
    {
        public string PageUrl { get; set; } = "https://chartink.com/screener/short-term-breakouts";
        public string ScanClause { get; set; } = string.Empty;
    }

    public class ChartinkService : IChartinkService
    {
        private readonly HttpClient _http;
        private readonly ChartinkSettings _settings;

        public ChartinkService(HttpClient http, ChartinkSettings settings)
        {
            _http = http;
            _settings = settings;
        }

        public async Task<List<WatchlistStockDto>> GetBreakoutsAsync()
        {
            if (string.IsNullOrWhiteSpace(_settings.ScanClause))
                throw new InvalidOperationException(
                    "Chartink scan clause is not set. Add it in User Secrets (see the setup steps).");

            // 1. Open the page: this gives us the session cookie and the security token
            var html = await _http.GetStringAsync(_settings.PageUrl);
            var match = Regex.Match(html, "<meta name=\"csrf-token\" content=\"([^\"]+)\"");
            if (!match.Success)
                throw new InvalidOperationException("Could not read the Chartink security token. The page may have changed.");

            // 2. Ask for the results, like the page's own JavaScript does
            using var req = new HttpRequestMessage(HttpMethod.Post, "https://chartink.com/screener/process");
            req.Headers.Add("x-csrf-token", match.Groups[1].Value);
            req.Headers.Add("X-Requested-With", "XMLHttpRequest");
            req.Content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("scan_clause", _settings.ScanClause)
            });

            using var resp = await _http.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException($"Chartink returned status {(int)resp.StatusCode}.");

            using var doc = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync());
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                return new List<WatchlistStockDto>();

            var list = new List<WatchlistStockDto>();
            foreach (var item in data.EnumerateArray())
            {
                var symbol = item.TryGetProperty("nsecode", out var s) ? s.GetString() : null;
                if (string.IsNullOrWhiteSpace(symbol)) continue;

                list.Add(new WatchlistStockDto
                {
                    Symbol = symbol.Trim().ToUpper(),
                    Name = item.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "",
                    Close = GetNumber(item, "close"),
                    PercentChange = GetNumber(item, "per_chg"),
                    Volume = (long)GetNumber(item, "volume")
                });
            }
            return list;
        }

        // Numbers can arrive as numbers or as text, so handle both
        private static decimal GetNumber(JsonElement item, string name)
        {
            if (!item.TryGetProperty(name, out var v)) return 0;
            if (v.ValueKind == JsonValueKind.Number) return v.GetDecimal();
            if (v.ValueKind == JsonValueKind.String &&
                decimal.TryParse(v.GetString(), System.Globalization.NumberStyles.Any,
                                 System.Globalization.CultureInfo.InvariantCulture, out var d)) return d;
            return 0;
        }
    }
}