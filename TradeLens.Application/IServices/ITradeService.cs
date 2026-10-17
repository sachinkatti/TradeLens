namespace TradeLens.Application
{
    public interface ITradeService
    {
        Task<List<TradeDto>> GetAllAsync();
        Task<TradeDto?> GetByIdAsync(int tradeId);
        Task<TradeDto> CreateAsync(TradeDto dto);
        Task<TradeDto?> UpdateAsync(int tradeId, TradeDto dto);
        Task<bool> DeleteAsync(int tradeId);
    }
}