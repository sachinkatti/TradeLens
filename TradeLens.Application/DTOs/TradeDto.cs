using System.ComponentModel.DataAnnotations;

namespace TradeLens.Application
{
    public class TradeDto
    {
        public int TradeId { get; set; }

        [Required, MaxLength(50)]
        public string Symbol { get; set; } = string.Empty;

        [Required, RegularExpression("BUY|SELL")]
        public string Side { get; set; } = "BUY";

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal EntryPrice { get; set; }
        public decimal? ExitPrice { get; set; }
        public DateTime TradeDate { get; set; }
    }
}