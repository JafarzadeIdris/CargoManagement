using CargoManagement.Domain.Entities;

namespace CargoManagement.Persistence.Contexts
{
    public class CargoManagementDbContext(DbContextOptions<CargoManagementDbContext> options) : DbContext(options)
    {
        public DbSet<ClientAppEntity> ClientApps { get; set; }
        public DbSet<ManifestEntity> Manifests { get; set; }
        public DbSet<PackageEntity> Packages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CargoManagementDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
