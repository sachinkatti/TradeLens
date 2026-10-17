using Microsoft.EntityFrameworkCore;
using TradeLens.Domain;

namespace TradeLens.Infrastructure
{
    public class TradeRepository : ITradeRepository
    {
        private readonly AppDbContext _db;
        public TradeRepository(AppDbContext db) => _db = db;

        public Task<List<Trade>> GetAllAsync() =>
            _db.Trades.AsNoTracking().OrderByDescending(t => t.TradeDate).ToListAsync();

        public Task<Trade?> GetByIdAsync(int tradeId) =>
            _db.Trades.FirstOrDefaultAsync(t => t.TradeId == tradeId);

        public async Task<Trade> AddAsync(Trade trade)
        {
            _db.Trades.Add(trade);
            await _db.SaveChangesAsync();
            return trade;
        }

        public async Task<Trade> UpdateAsync(Trade trade)
        {
            _db.Trades.Update(trade);
            await _db.SaveChangesAsync();
            return trade;
        }

        public async Task<bool> DeleteAsync(int tradeId)
        {
            var trade = await _db.Trades.FirstOrDefaultAsync(t => t.TradeId == tradeId);
            if (trade is null) return false;

            _db.Trades.Remove(trade);   // becomes soft delete in SaveChangesAsync
            await _db.SaveChangesAsync();
            return true;
        }
    }
}