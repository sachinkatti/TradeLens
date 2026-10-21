using TradeLens.Infrastructure;

namespace TradeLens.API
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _accessor;
        public CurrentUserService(IHttpContextAccessor accessor) => _accessor = accessor;

        // "sub" is the user id claim inside our JWT
        public string? UserId => _accessor.HttpContext?.User.FindFirst("sub")?.Value;
    }
}