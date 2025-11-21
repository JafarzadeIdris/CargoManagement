using CargoManagement.Application.Abstraction.Repository;
using CargoManagement.Application.Abstractions.Repository;
using CargoManagement.Domain.Entities;
using CargoManagement.Persistence.Repositories;
using CargoManagement.Persistence.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
namespace CargoManagement.Persistence
{
    public static class PersistenceDependencyInjection
    {
        public static IServiceCollection AddPersistenceLayer(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPackageRepository,PackageRepository>();
            services.AddScoped<IManifestRepository, ManifestRepository>();


            services.AddDbContext<CargoManagementDbContext>(options =>
                 options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            return services;
        }

        public static void ApplyMigrations(this IHost app)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<CargoManagementDbContext>>();
            var context = scope.ServiceProvider.GetRequiredService<CargoManagementDbContext>();

            logger.LogInformation("Applying database migrations...");
            context.Database.Migrate();
            logger.LogInformation("Migrations applied.");

            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<ClientAppEntity>>();

            logger.LogInformation("Seeding database...");
            DatabaseSeeder.Seed(context, passwordHasher);
            logger.LogInformation("Database seeding completed.");
        }
    }
}
