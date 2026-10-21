using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TradeLens.Application;
using TradeLens.Infrastructure;

namespace TradeLens.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly ICurrentUserService _currentUser;

        public AuthController(IAuthService auth, ICurrentUserService currentUser)
        {
            _auth = auth;
            _currentUser = currentUser;
        }

        [HttpPost("register")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Register(RegisterDto dto) =>
            Ok(await _auth.RegisterAsync(dto));

        [HttpPost("login")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login(LoginDto dto) =>
            Ok(await _auth.LoginAsync(dto));

        [HttpPost("refresh")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Refresh(RefreshRequestDto dto) =>
            Ok(await _auth.RefreshAsync(dto.RefreshToken));

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshRequestDto dto)
        {
            await _auth.LogoutAsync(dto.RefreshToken);
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userId = _currentUser.UserId;
            if (userId is null) return Unauthorized();

            var me = await _auth.GetMeAsync(userId);
            return me is null ? Unauthorized() : Ok(me);
        }
    }
}