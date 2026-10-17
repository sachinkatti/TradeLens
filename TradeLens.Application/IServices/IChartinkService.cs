namespace TradeLens.Application
{
    public interface IChartinkService
    {
        Task<List<WatchlistStockDto>> GetBreakoutsAsync();
    }
}