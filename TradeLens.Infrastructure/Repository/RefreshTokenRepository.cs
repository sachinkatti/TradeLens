using Microsoft.EntityFrameworkCore;
using TradeLens.Domain;

namespace TradeLens.Infrastructure
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _db;
        public RefreshTokenRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(RefreshToken token)
        {
            _db.RefreshTokens.Add(token);
            await _db.SaveChangesAsync();
        }

        public Task<RefreshToken?> GetByHashAsync(string tokenHash) =>
            _db.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == tokenHash);

        public Task SaveAsync() => _db.SaveChangesAsync();

        public async Task RevokeAllForUserAsync(string userId)
        {
            var active = await _db.RefreshTokens
                .Where(r => r.UserId == userId && r.RevokedAt == null)
                .ToListAsync();

            foreach (var token in active) token.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}