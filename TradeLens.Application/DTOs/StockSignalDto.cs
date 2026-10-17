using System.ComponentModel.DataAnnotations;

namespace TradeLens.Application
{
    public class CandleDto
    {
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public decimal PrevClose { get; set; }
        public long Volume { get; set; }
        public decimal DeliveryPercent { get; set; }
    }

    public class SessionPairDto
    {
        public CandleDto Yesterday { get; set; } = new();
        public CandleDto Today { get; set; } = new();
    }

    public class MarketSnapshotDto
    {
        public DateOnly TodayDate { get; set; }
        public DateOnly PreviousDate { get; set; }
        public Dictionary<string, SessionPairDto> Stocks { get; set; } = new();
    }

    public class AnalyzeRequestDto
    {
        [Required, MinLength(1), MaxLength(50)]
        public List<string> Symbols { get; set; } = new();
    }

    // One row of the Chartink list
    public class WatchlistStockDto
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Close { get; set; }
        public decimal PercentChange { get; set; }
        public long Volume { get; set; }
    }

    public class StockSignalDto
    {
        [Required, MaxLength(50)]
        public string Symbol { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public decimal Close { get; set; }
        public decimal PercentChange { get; set; }
        public long Volume { get; set; }
        public decimal DeliveryPercent { get; set; }

        // Today's levels (from yesterday's candle)
        public decimal TodayPivot { get; set; }
        public decimal TodayR1 { get; set; }
        public bool ClosedAboveR1 { get; set; }

        // Tomorrow's levels (from today's candle)
        public decimal Pivot { get; set; }
        public decimal R1 { get; set; }
        public decimal R2 { get; set; }
        public decimal S1 { get; set; }
        public decimal S2 { get; set; }

        public string Pattern { get; set; } = "None";
        public int Score { get; set; }

        [RegularExpression("BUY WATCH|WAIT|AVOID|NO DATA")]
        public string Signal { get; set; } = "WAIT";

        public decimal Entry { get; set; }
        public decimal StopLoss { get; set; }
        public decimal Target1 { get; set; }
        public decimal Target2 { get; set; }
    }

    public class ScanResultDto
    {
        public string SessionDate { get; set; } = string.Empty;
        public string PreviousDate { get; set; } = string.Empty;
        public int Scanned { get; set; }
        public int Matches { get; set; }
        public List<StockSignalDto> Stocks { get; set; } = new();
    }
}