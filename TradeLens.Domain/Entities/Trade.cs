namespace TradeLens.Domain
{
    public class Trade : BaseEntity
    {
        public int TradeId { get; set; }
        public string UserId { get; set; } = string.Empty;   // owner of this trade
        public string Symbol { get; set; } = string.Empty;
        public string Side { get; set; } = "BUY";
        public int Quantity { get; set; }
        public decimal EntryPrice { get; set; }
        public decimal? ExitPrice { get; set; }
        public DateTime TradeDate { get; set; }
    }
}