using TradeLens.Application;
using Xunit;

namespace TradeLens.Tests
{
    public class SignalServiceTests
    {
        private readonly SignalService _service = new();

        private static TradeLens.Application.CandleDto Candle(decimal open, decimal high, decimal low,
                                                              decimal close, long volume = 1_000_000) =>
            new TradeLens.Application.CandleDto
            {
                Open = open,
                High = high,
                Low = low,
                Close = close,
                Volume = volume
            };

        [Fact]
        public void Pivot_levels_are_calculated_from_todays_candle()
        {
            var y = Candle(95, 110, 90, 100);
            var t = Candle(104, 118, 103, 116);

            var r = _service.Analyze("TEST", y, t);

            // P = (118 + 103 + 116) / 3 = 112.33
            Assert.Equal(112.33m, r.Pivot);
            Assert.Equal(121.67m, r.R1);    // 2P - Low
            Assert.Equal(106.67m, r.S1);    // 2P - High
            Assert.Equal(127.33m, r.R2);    // P + (High - Low)
            Assert.Equal(97.33m, r.S2);     // P - (High - Low)
        }

        [Fact]
        public void Todays_R1_comes_from_yesterdays_candle()
        {
            var y = Candle(95, 110, 90, 100);    // P = 100, R1 = 2*100 - 90 = 110
            var t = Candle(104, 118, 103, 116);

            var r = _service.Analyze("TEST", y, t);

            Assert.Equal(100m, r.TodayPivot);
            Assert.Equal(110m, r.TodayR1);
            Assert.True(r.ClosedAboveR1);        // 116 > 110
        }

        [Fact]
        public void Strong_green_close_above_R1_gives_buy_watch_with_levels()
        {
            var y = Candle(95, 110, 90, 100, volume: 1_000_000);
            var t = Candle(104, 118, 103, 116, volume: 1_500_000);

            var r = _service.Analyze("TEST", y, t);

            Assert.Equal("BUY WATCH", r.Signal);
            Assert.Equal(5, r.Score);            // above pivot 1 + above R1 2 + near high 1 + volume up 1
            Assert.Equal(118m, r.Entry);         // today's high
            Assert.Equal(103m, r.StopLoss);      // today's low
            Assert.Equal(121.67m, r.Target1);
            Assert.Equal(127.33m, r.Target2);
        }

        [Fact]
        public void Close_below_R1_is_not_a_buy_watch()
        {
            var y = Candle(95, 110, 90, 100);
            var t = Candle(101, 108, 100, 105);   // closes below R1 of 110

            var r = _service.Analyze("TEST", y, t);

            Assert.False(r.ClosedAboveR1);
            Assert.Equal("WAIT", r.Signal);
        }

        [Fact]
        public void Detects_bullish_engulfing()
        {
            var y = Candle(100, 102, 94, 95);     // red candle
            var t = Candle(94, 106, 93, 104);     // green candle covering the red body

            var r = _service.Analyze("TEST", y, t);

            Assert.Equal("Bullish Engulfing", r.Pattern);
        }

        [Fact]
        public void Detects_bearish_engulfing_and_avoids()
        {
            var y = Candle(100, 106, 99, 105);    // green candle
            var t = Candle(106, 107, 97, 98);     // red candle covering the green body

            var r = _service.Analyze("TEST", y, t);

            Assert.Equal("Bearish Engulfing", r.Pattern);
            Assert.Equal("AVOID", r.Signal);
        }

        [Fact]
        public void Detects_hammer()
        {
            var y = Candle(100, 104, 98, 101);
            var t = Candle(100, 101.2m, 96, 101); // small body, long lower wick

            var r = _service.Analyze("TEST", y, t);

            Assert.Equal("Hammer", r.Pattern);
        }

        [Fact]
        public void Detects_doji()
        {
            var y = Candle(100, 104, 96, 100);
            var t = Candle(100, 105, 95, 100.5m); // tiny body, wicks on both sides

            var r = _service.Analyze("TEST", y, t);

            Assert.Equal("Doji", r.Pattern);
        }
    }
}