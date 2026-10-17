namespace TradeLens.Infrastructure
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
    }
}