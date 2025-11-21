using CargoManagement.Application.Behavior;
using CargoManagement.Application.MapperProfiles;
using CargoManagement.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
namespace CargoManagement.Application
{
    public static class ApplicationDependencyInjection
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(typeof(ApplicationDependencyInjection).Assembly);
                config.AddOpenBehavior(typeof(ValidationPipelineBehavior<,>));
            });
            services.AddScoped<IPasswordHasher<ClientAppEntity>, PasswordHasher<ClientAppEntity>>();

            services.AddValidatorsFromAssembly(typeof(ApplicationDependencyInjection).Assembly);

            services.AddAutoMapper(cfg => { cfg.AddProfile<MapperProfile>(); });
            return services;
        }
    }
}
