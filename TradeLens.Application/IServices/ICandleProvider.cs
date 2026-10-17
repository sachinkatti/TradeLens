namespace TradeLens.Application
{
    public interface ICandleProvider
    {
        Task<(CandleDto Yesterday, CandleDto Today)?> GetLastTwoDailyCandlesAsync(string symbol);
    }
}