using TradeLens.Domain;

namespace TradeLens.Infrastructure
{
    public interface ITradeRepository
    {
        Task<List<Trade>> GetAllAsync();
        Task<Trade?> GetByIdAsync(int tradeId);
        Task<Trade> AddAsync(Trade trade);
        Task<Trade> UpdateAsync(Trade trade);
        Task<bool> DeleteAsync(int tradeId);
    }
}