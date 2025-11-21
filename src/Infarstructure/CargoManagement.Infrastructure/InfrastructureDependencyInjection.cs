using CargoManagement.Application.Abstraction.Auth;
using CargoManagement.Infrastructure.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CargoManagement.Infrastructure
{
    public static class InfrastructureDependencyInjection
    {
        public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {

            services.Configure<JwtOptions>(configuration.GetSection("Jwt"));

            services.AddScoped<ITokenProvider, JwtTokenProvider>();

            services.AddHttpContextAccessor();

            services.AddScoped<ICurrentUserService, CurrentUserService>();

            return services;
        }
    }
}
