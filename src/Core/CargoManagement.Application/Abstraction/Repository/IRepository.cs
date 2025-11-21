using CargoManagement.Application.Common;
using CargoManagement.Domain.Common;
using System.Linq.Expressions;

namespace CargoManagement.Application.Abstraction.Repository
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? method, CancellationToken cancellationToken);
        Task AddAsync(TEntity entity, CancellationToken cancellationToken);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> method, CancellationToken cancellationToken);
        Task<bool> IsExistByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<PaginateResponse<TEntity>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    }
}
