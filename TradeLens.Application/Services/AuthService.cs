using Microsoft.AspNetCore.Identity;
using TradeLens.Domain;
using TradeLens.Infrastructure;

namespace TradeLens.Application
{
    public class AuthService : IAuthService
    {
        private const string InvalidLogin = "Invalid email or password.";
        private const string SessionExpired = "Your session has expired. Please sign in again.";

        private readonly UserManager<ApplicationUser> _users;
        private readonly ITokenService _tokens;
        private readonly IRefreshTokenRepository _refreshTokens;
        private readonly JwtSettings _jwt;

        public AuthService(UserManager<ApplicationUser> users, ITokenService tokens,
                           IRefreshTokenRepository refreshTokens, JwtSettings jwt)
        {
            _users = users;
            _tokens = tokens;
            _refreshTokens = refreshTokens;
            _jwt = jwt;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = dto.FullName.Trim()
            };

            var result = await _users.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new AppException(string.Join(" ", result.Errors.Select(e => e.Description)), 400);

            await _users.AddToRoleAsync(user, "User");
            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _users.FindByEmailAsync(dto.Email.Trim().ToLowerInvariant());
            if (user is null || !user.IsActive)
                throw new AppException(InvalidLogin, 401);

            if (await _users.IsLockedOutAsync(user))
                throw new AppException("Too many failed attempts. Try again in a few minutes.", 429);

            if (!await _users.CheckPasswordAsync(user, dto.Password))
            {
                await _users.AccessFailedAsync(user);   // counts toward the lockout
                throw new AppException(InvalidLogin, 401);
            }

            await _users.ResetAccessFailedCountAsync(user);
            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
        {
            var stored = await _refreshTokens.GetByHashAsync(_tokens.Hash(refreshToken));
            if (stored is null)
                throw new AppException(SessionExpired, 401);

            if (stored.RevokedAt is not null)
            {
                // A used token came back, which may mean it was stolen: end all sessions of this user
                await _refreshTokens.RevokeAllForUserAsync(stored.UserId);
                throw new AppException(SessionExpired, 401);
            }

            if (stored.ExpiresAt <= DateTime.UtcNow)
                throw new AppException(SessionExpired, 401);

            var user = await _users.FindByIdAsync(stored.UserId);
            if (user is null || !user.IsActive)
                throw new AppException(SessionExpired, 401);

            stored.RevokedAt = DateTime.UtcNow;   // each refresh token works only once
            await _refreshTokens.SaveAsync();

            return await IssueTokensAsync(user);
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var stored = await _refreshTokens.GetByHashAsync(_tokens.Hash(refreshToken));
            if (stored is null || stored.RevokedAt is not null) return;

            stored.RevokedAt = DateTime.UtcNow;
            await _refreshTokens.SaveAsync();
        }

        public async Task<UserDto?> GetMeAsync(string userId)
        {
            var user = await _users.FindByIdAsync(userId);
            if (user is null || !user.IsActive) return null;

            return ToDto(user, await _users.GetRolesAsync(user));
        }

        private async Task<AuthResponseDto> IssueTokensAsync(ApplicationUser user)
        {
            var roles = await _users.GetRolesAsync(user);
            var accessToken = _tokens.CreateAccessToken(user, roles);
            var refreshToken = _tokens.CreateRefreshToken();

            await _refreshTokens.AddAsync(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokens.Hash(refreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays)
            });

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes),
                User = ToDto(user, roles)
            };
        }

        private static UserDto ToDto(ApplicationUser user, IEnumerable<string> roles) => new()
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles.ToList()
        };
    }
}