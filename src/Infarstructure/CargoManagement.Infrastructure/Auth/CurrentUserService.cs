using CargoManagement.Application.Abstraction.Auth;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CargoManagement.Infrastructure.Auth
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        private const string ClientIdClaim = "ClientAppId";
        public Guid? UserId
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;

                if (httpContext?.User?.Identity?.IsAuthenticated != true)
                    return null;

                var claimValue = httpContext.User.FindFirstValue(ClientIdClaim);

                if (Guid.TryParse(claimValue, out var guid))
                    return guid;

                return null;
            }
        }
    }
}
