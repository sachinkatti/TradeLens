using TradeLens.Domain;
using TradeLens.Infrastructure;

namespace TradeLens.Application
{
    public class TradeService : ITradeService
    {
        private readonly ITradeRepository _repo;
        public TradeService(ITradeRepository repo) => _repo = repo;

        public async Task<List<TradeDto>> GetAllAsync() =>
            (await _repo.GetAllAsync()).Select(ToDto).ToList();

        public async Task<TradeDto?> GetByIdAsync(int tradeId)
        {
            var trade = await _repo.GetByIdAsync(tradeId);
            return trade is null ? null : ToDto(trade);
        }

        public async Task<TradeDto> CreateAsync(TradeDto dto)
        {
            var trade = new Trade();
            Apply(trade, dto);
            return ToDto(await _repo.AddAsync(trade));
        }

        public async Task<TradeDto?> UpdateAsync(int tradeId, TradeDto dto)
        {
            var trade = await _repo.GetByIdAsync(tradeId);
            if (trade is null) return null;

            Apply(trade, dto);
            return ToDto(await _repo.UpdateAsync(trade));
        }

        public Task<bool> DeleteAsync(int tradeId) => _repo.DeleteAsync(tradeId);

        private static void Apply(Trade trade, TradeDto dto)
        {
            trade.Symbol = dto.Symbol.Trim().ToUpper();
            trade.Side = dto.Side;
            trade.Quantity = dto.Quantity;
            trade.EntryPrice = dto.EntryPrice;
            trade.ExitPrice = dto.ExitPrice;
            trade.TradeDate = dto.TradeDate;
        }

        private static TradeDto ToDto(Trade t) => new()
        {
            TradeId = t.TradeId,
            Symbol = t.Symbol,
            Side = t.Side,
            Quantity = t.Quantity,
            EntryPrice = t.EntryPrice,
            ExitPrice = t.ExitPrice,
            TradeDate = t.TradeDate
        };
    }
}