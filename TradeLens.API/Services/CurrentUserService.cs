using System.Security.Claims;
using TradeLens.Infrastructure;

namespace TradeLens.API
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _accessor;
        public CurrentUserService(IHttpContextAccessor accessor) => _accessor = accessor;

        public string? UserId =>
            _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}