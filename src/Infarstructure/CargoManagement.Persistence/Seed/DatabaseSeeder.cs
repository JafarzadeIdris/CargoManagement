using CargoManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CargoManagement.Persistence.Seed
{
    public class DatabaseSeeder
    {
        public static void Seed(CargoManagementDbContext context, IPasswordHasher<ClientAppEntity> passwordHasher)
        {
            if (!context.ClientApps.Any())
            {
                var clientApp = new ClientAppEntity(
                    name: "CargoApp",
                    clientId: "CargoManagement",
                    clientSecretHash:"Test",
                    isActive: true
                );
                var clientSecretHash = passwordHasher.HashPassword(clientApp, "SuperSecretPassword123!");
                clientApp.SetClientSecretHash(clientSecretHash);
                context.ClientApps.Add(clientApp);

                var packages = new List<PackageEntity>
                     {
                         new PackageEntity(10, 20, 15, 5, "John Doe", "Alice Johnson", "New York, USA"),
                         new PackageEntity(7, 12, 10, 4, "Michael Brown", "Sophia Adams", "Los Angeles, USA"),
                         new PackageEntity(15, 25, 20, 10, "Emma Clark", "David Wilson", "Chicago, USA"),
                         new PackageEntity(5, 10, 8, 3, "James Bond", "Agent Smith", "London, UK"),
                         new PackageEntity(22, 30, 18, 12, "Bruce Wayne", "Clark Kent", "Gotham City")
                     };

                foreach (var package in packages)
                {
                    package.CreatedByClientId = clientApp.Id;
                    package.CreatedDate = DateTime.UtcNow;

                    context.Packages.Add(package);
                }

                context.SaveChanges();
            }
        }
    }
}
