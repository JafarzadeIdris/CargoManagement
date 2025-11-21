
using CargoManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MiniInventoryOrder.Persistence.Seed
{
    public class DatabaseSeeder
    {
        public static void Seed(CargoManagementDbContext context)
        {
            if (!context.ClientApps.Any())
            {
                var clientApp = new ClientAppEntity(
                    name: "CargoApp",
                    clientId: "CargoManagement",
                    clientSecretHash: "AQAAAAIAAYagAAAAEJXpcG+dP60tdgneDI3DSG607V3zh5sAiC+6+KGD8Jm7sRDVoidqTpMyT4VGJzGaqg==", 
                    isActive: true
                );
                context.ClientApps.Add(clientApp);
                context.SaveChanges();
            }
        }
    }
}
