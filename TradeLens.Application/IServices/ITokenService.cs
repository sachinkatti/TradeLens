using TradeLens.Domain;

namespace TradeLens.Application
{
    public interface ITokenService
    {
        string CreateAccessToken(ApplicationUser user, IEnumerable<string> roles);
        string CreateRefreshToken();
        string Hash(string token);
    }
}