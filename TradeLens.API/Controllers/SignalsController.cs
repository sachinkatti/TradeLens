using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeLens.Application;

namespace TradeLens.API
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SignalsController : ControllerBase
    {
        // Filters for the scans (change these numbers any time)
        private const decimal MinPrice = 20m;
        private const long MinVolume = 100000;
        private const decimal MinTurnover = 10000000m;     // ₹1 crore traded value
        private const decimal MaxChangePercent = 15m;      // skip circuit and spike stocks
        private const int MaxResults = 30;

        private readonly ISignalService _signals;
        private readonly ICandleProvider _candles;
        private readonly IChartinkService _chartink;
        private readonly IBhavcopyService _bhav;

        public SignalsController(ISignalService signals, ICandleProvider candles,
                                 IChartinkService chartink, IBhavcopyService bhav)
        {
            _signals = signals;
            _candles = candles;
            _chartink = chartink;
            _bhav = bhav;
        }

        // Scan ALL NSE stocks: closed above R1 on a strong green candle
        [HttpGet("r1-breakouts")]
        public async Task<IActionResult> R1Breakouts()
        {
            try
            {
                var snap = await _bhav.GetLatestAsync();
                var picks = new List<StockSignalDto>();

                foreach (var (symbol, pair) in snap.Stocks)
                {
                    var y = pair.Yesterday;
                    var t = pair.Today;

                    if (t.Close < MinPrice) continue;
                    if (t.Volume < MinVolume) continue;
                    if (t.Close * t.Volume < MinTurnover) continue;
                    if (t.PrevClose <= 0) continue;

                    // Yesterday's close must match today's previous close, or a split/bonus changed the price
                    if (Math.Abs(y.Close - t.PrevClose) / t.PrevClose > 0.01m) continue;

                    var change = (t.Close - t.PrevClose) / t.PrevClose * 100;
                    if (change > MaxChangePercent) continue;

                    var row = _signals.Analyze(symbol, y, t);
                    if (!row.ClosedAboveR1 || row.Signal != "BUY WATCH") continue;

                    row.Close = t.Close;
                    row.PercentChange = Math.Round(change, 2);
                    row.Volume = t.Volume;
                    row.DeliveryPercent = t.DeliveryPercent;
                    picks.Add(row);
                }

                var top = picks
                    .OrderByDescending(r => r.Score)
                    .ThenByDescending(r => r.Close * r.Volume)
                    .Take(MaxResults)
                    .ToList();

                return Ok(new ScanResultDto
                {
                    SessionDate = snap.TodayDate.ToString("yyyy-MM-dd"),
                    PreviousDate = snap.PreviousDate.ToString("yyyy-MM-dd"),
                    Scanned = snap.Stocks.Count,
                    Matches = picks.Count,
                    Stocks = top
                });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(502, new { message = ex.Message });
            }
        }

        // Fetch the Chartink list automatically and analyze every stock
        [HttpGet("breakouts")]
        public async Task<IActionResult> Breakouts()
        {
            try
            {
                var list = await _chartink.GetBreakoutsAsync();
                var rows = new List<StockSignalDto>();

                foreach (var stock in list)
                {
                    var row = await BuildRowAsync(stock.Symbol, stock.Volume, stock.PercentChange);
                    row.Name = stock.Name;
                    row.Close = stock.Close;
                    row.PercentChange = stock.PercentChange;
                    row.Volume = stock.Volume;
                    rows.Add(row);
                }

                return Ok(rows
                    .OrderBy(r => r.Signal == "NO DATA")
                    .ThenByDescending(r => r.Score));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(502, new { message = ex.Message });
            }
        }

        // Manual fallback: the user pastes symbols
        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze(AnalyzeRequestDto req)
        {
            try
            {
                var rows = new List<StockSignalDto>();
                var symbols = req.Symbols
                    .Select(s => s.Trim().ToUpper())
                    .Where(s => s.Length > 0)
                    .Distinct();

                foreach (var symbol in symbols)
                    rows.Add(await BuildRowAsync(symbol, long.MaxValue, 0));

                return Ok(rows
                    .OrderBy(r => r.Signal == "NO DATA")
                    .ThenByDescending(r => r.Score));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(502, new { message = ex.Message });
            }
        }

        private async Task<StockSignalDto> BuildRowAsync(string symbol, long volume, decimal percentChange)
        {
            if (volume < MinVolume)
                return new StockSignalDto { Symbol = symbol, Signal = "NO DATA", Pattern = "Low volume" };

            if (percentChange > MaxChangePercent)
                return new StockSignalDto { Symbol = symbol, Signal = "NO DATA", Pattern = "Too volatile" };

            var candles = await _candles.GetLastTwoDailyCandlesAsync(symbol);
            if (candles is null)
                return new StockSignalDto { Symbol = symbol, Signal = "NO DATA", Pattern = "No candle data" };

            return _signals.Analyze(symbol, candles.Value.Yesterday, candles.Value.Today);
        }
    }
}