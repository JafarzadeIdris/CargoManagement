using CargoManagement.Application.Abstractions.Repository;

namespace CargoManagement.Persistence.Repositories
{
    public class UnitOfWork(CargoManagementDbContext dbContext) : IUnitOfWork
    {
        private readonly CargoManagementDbContext _dbContext = dbContext;

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public void Dispose() => _dbContext.Dispose();
    }
}
