using TradeLens.Domain;

namespace TradeLens.Infrastructure
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByHashAsync(string tokenHash);
        Task SaveAsync();
        Task RevokeAllForUserAsync(string userId);
    }
}