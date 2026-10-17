namespace TradeLens.Application
{
    public interface ISignalService
    {
        StockSignalDto Analyze(string symbol, CandleDto yesterday, CandleDto today);
    }
}