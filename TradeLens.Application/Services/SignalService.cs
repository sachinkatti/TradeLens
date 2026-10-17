namespace TradeLens.Application
{
    public class SignalService : ISignalService
    {
        public StockSignalDto Analyze(string symbol, CandleDto y, CandleDto t)
        {
            // Today's levels come from yesterday's candle
            var todayPivot = (y.High + y.Low + y.Close) / 3;
            var todayR1 = 2 * todayPivot - y.Low;

            // Tomorrow's levels come from today's candle
            var p = (t.High + t.Low + t.Close) / 3;
            var r1 = 2 * p - t.Low;
            var s1 = 2 * p - t.High;
            var r2 = p + (t.High - t.Low);
            var s2 = p - (t.High - t.Low);

            var range = t.High - t.Low;
            var closedAboveR1 = t.Close > todayR1;
            var greenCandle = t.Close > t.Open;
            var closeNearHigh = range > 0 && (t.High - t.Close) <= range * 0.25m;
            var volumeUp = t.Volume > y.Volume;

            var (pattern, patternScore) = DetectPattern(y, t);

            var score = patternScore;
            score += t.Close > todayPivot ? 1 : -1;
            if (closedAboveR1) score += 2;
            if (closeNearHigh) score += 1;
            if (volumeUp) score += 1;

            var signal = closedAboveR1 && greenCandle && closeNearHigh ? "BUY WATCH"
                       : score <= -2 ? "AVOID"
                       : "WAIT";

            return new StockSignalDto
            {
                Symbol = symbol,
                TodayPivot = Math.Round(todayPivot, 2),
                TodayR1 = Math.Round(todayR1, 2),
                ClosedAboveR1 = closedAboveR1,
                Pivot = Math.Round(p, 2),
                R1 = Math.Round(r1, 2),
                R2 = Math.Round(r2, 2),
                S1 = Math.Round(s1, 2),
                S2 = Math.Round(s2, 2),
                Pattern = pattern,
                Score = score,
                Signal = signal,
                Entry = t.High,                  // buy only if price crosses today's high
                StopLoss = t.Low,                // exit if price falls below today's low
                Target1 = Math.Round(r1, 2),
                Target2 = Math.Round(r2, 2)
            };
        }

        private static (string, int) DetectPattern(CandleDto y, CandleDto t)
        {
            var body = Math.Abs(t.Close - t.Open);
            var range = t.High - t.Low;
            var upperWick = t.High - Math.Max(t.Open, t.Close);
            var lowerWick = Math.Min(t.Open, t.Close) - t.Low;

            bool prevRed = y.Close < y.Open;
            bool prevGreen = y.Close > y.Open;
            bool todayGreen = t.Close > t.Open;
            bool todayRed = t.Close < t.Open;

            if (prevRed && todayGreen && t.Open <= y.Close && t.Close >= y.Open)
                return ("Bullish Engulfing", 2);
            if (prevGreen && todayRed && t.Open >= y.Close && t.Close <= y.Open)
                return ("Bearish Engulfing", -2);
            if (body > 0 && lowerWick >= 2 * body && upperWick <= body)
                return ("Hammer", 2);
            if (body > 0 && upperWick >= 2 * body && lowerWick <= body)
                return ("Shooting Star", -2);
            if (range > 0 && body <= range * 0.1m)
                return ("Doji", 0);

            return ("None", 0);
        }
    }
}