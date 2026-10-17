namespace TradeLens.Application
{
    public interface IBhavcopyService
    {
        // Latest two trading sessions for every NSE equity stock
        Task<MarketSnapshotDto> GetLatestAsync();
    }
}