namespace TradeLens.Application
{
    public class NseCandleProvider : ICandleProvider
    {
        private readonly IBhavcopyService _bhav;
        public NseCandleProvider(IBhavcopyService bhav) => _bhav = bhav;

        public async Task<(CandleDto Yesterday, CandleDto Today)?> GetLastTwoDailyCandlesAsync(string symbol)
        {
            var snap = await _bhav.GetLatestAsync();
            if (snap.Stocks.TryGetValue(symbol.Trim().ToUpperInvariant(), out var pair))
                return (pair.Yesterday, pair.Today);

            return null;
        }
    }
}