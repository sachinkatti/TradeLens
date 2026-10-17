using System.Collections.Concurrent;
using System.Globalization;
using System.Net;

namespace TradeLens.Application
{
    public class BhavcopyService : IBhavcopyService
    {
        private const string UrlFormat =
            "https://nsearchives.nseindia.com/products/content/sec_bhavdata_full_{0}.csv";

        // Past days never change, so we keep them in memory
        private static readonly ConcurrentDictionary<DateOnly, Dictionary<string, CandleDto>> _days = new();
        private static readonly ConcurrentDictionary<DateOnly, bool> _holidays = new();

        private static MarketSnapshotDto? _snapshot;
        private static DateTime _snapshotAt;
        private static readonly SemaphoreSlim _lock = new(1, 1);

        private readonly HttpClient _http;
        public BhavcopyService(HttpClient http) => _http = http;

        public async Task<MarketSnapshotDto> GetLatestAsync()
        {
            if (_snapshot is not null && DateTime.UtcNow - _snapshotAt < TimeSpan.FromMinutes(10))
                return _snapshot;

            await _lock.WaitAsync();
            try
            {
                if (_snapshot is not null && DateTime.UtcNow - _snapshotAt < TimeSpan.FromMinutes(10))
                    return _snapshot;

                _snapshot = await BuildAsync();
                _snapshotAt = DateTime.UtcNow;
                return _snapshot;
            }
            finally { _lock.Release(); }
        }

        private async Task<MarketSnapshotDto> BuildAsync()
        {
            var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var todayDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTime.UtcNow, ist));

            // Walk back day by day until we have two trading sessions
            var found = new List<(DateOnly Date, Dictionary<string, CandleDto> Rows)>();
            for (var i = 0; i < 15 && found.Count < 2; i++)
            {
                var date = todayDate.AddDays(-i);
                if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;

                var rows = await GetDayAsync(date, todayDate);
                if (rows is not null) found.Add((date, rows));
            }

            if (found.Count < 2)
                throw new InvalidOperationException(
                    "Could not download two days of NSE data. Open the NSE file URL in your browser to check it works.");

            var latest = found[0];
            var previous = found[1];

            var snap = new MarketSnapshotDto { TodayDate = latest.Date, PreviousDate = previous.Date };
            foreach (var (symbol, candle) in latest.Rows)
            {
                if (previous.Rows.TryGetValue(symbol, out var prevCandle))
                    snap.Stocks[symbol] = new SessionPairDto { Yesterday = prevCandle, Today = candle };
            }
            return snap;
        }

        private async Task<Dictionary<string, CandleDto>?> GetDayAsync(DateOnly date, DateOnly todayDate)
        {
            if (_days.TryGetValue(date, out var cached)) return cached;
            if (_holidays.ContainsKey(date)) return null;

            var url = string.Format(UrlFormat, date.ToString("ddMMyyyy", CultureInfo.InvariantCulture));

            HttpResponseMessage resp;
            try { resp = await _http.GetAsync(url); }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new InvalidOperationException("Cannot reach NSE: " + ex.Message);
            }

            using (resp)
            {
                if (resp.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
                {
                    // Holiday, or today's file is not published yet
                    if (date < todayDate && resp.StatusCode == HttpStatusCode.NotFound)
                        _holidays[date] = true;
                    return null;
                }

                if (!resp.IsSuccessStatusCode)
                    throw new InvalidOperationException($"NSE returned status {(int)resp.StatusCode}.");

                var rows = Parse(await resp.Content.ReadAsStringAsync());
                if (rows.Count == 0) return null;

                _days[date] = rows;
                return rows;
            }
        }

        private static Dictionary<string, CandleDto> Parse(string csv)
        {
            var result = new Dictionary<string, CandleDto>(StringComparer.OrdinalIgnoreCase);
            using var reader = new StringReader(csv);

            var header = reader.ReadLine();
            if (header is null) return result;

            var cols = header.Split(',').Select(h => h.Trim().ToUpperInvariant()).ToList();
            int iSym = cols.IndexOf("SYMBOL"), iSeries = cols.IndexOf("SERIES"),
                iPrev = cols.IndexOf("PREV_CLOSE"), iOpen = cols.IndexOf("OPEN_PRICE"),
                iHigh = cols.IndexOf("HIGH_PRICE"), iLow = cols.IndexOf("LOW_PRICE"),
                iClose = cols.IndexOf("CLOSE_PRICE"), iVol = cols.IndexOf("TTL_TRD_QNTY"),
                iDeliv = cols.IndexOf("DELIV_PER");

            if (new[] { iSym, iSeries, iPrev, iOpen, iHigh, iLow, iClose, iVol }.Any(i => i < 0))
                throw new InvalidOperationException("NSE file format changed. Header was: " + header);

            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                var p = line.Split(',');
                if (p.Length < cols.Count) continue;
                if (p[iSeries].Trim() != "EQ") continue;            // regular equity only

                var candle = new CandleDto
                {
                    Open = Num(p[iOpen]),
                    High = Num(p[iHigh]),
                    Low = Num(p[iLow]),
                    Close = Num(p[iClose]),
                    PrevClose = Num(p[iPrev]),
                    Volume = (long)Num(p[iVol]),
                    DeliveryPercent = iDeliv >= 0 ? Num(p[iDeliv]) : 0
                };
                if (candle.Close <= 0 || candle.High <= 0) continue;

                result[p[iSym].Trim().ToUpperInvariant()] = candle;
            }
            return result;
        }

        private static decimal Num(string s) =>
            decimal.TryParse(s.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0;
    }
}