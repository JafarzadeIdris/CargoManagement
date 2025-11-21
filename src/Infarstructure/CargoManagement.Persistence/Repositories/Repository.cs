using CargoManagement.Application.Abstraction.Auth;
using CargoManagement.Application.Abstraction.Repository;
using CargoManagement.Domain.Common;
using System.Linq.Expressions;

namespace CargoManagement.Persistence.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly CargoManagementDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        public Repository(CargoManagementDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken)
        {
            if (entity is AuditableEntity auditableEntity)
            {
                var clientId = _currentUserService.UserId;
                if (clientId is not null)
                    auditableEntity.CreatedByClientId = clientId.Value;
            }

            await _context.Set<TEntity>().AddAsync(entity, cancellationToken);
        }

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }
        public void Update(TEntity entity)
        {
            entity.UpdatedDate = DateTime.UtcNow;
            _context.Set<TEntity>().Update(entity);
        }
        public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? method, CancellationToken cancellationToken)
        {
            if (method is null)
                return await _context.Set<TEntity>().ToListAsync(cancellationToken);
            return await _context.Set<TEntity>().Where(method).ToListAsync(cancellationToken);
        }

        public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> method, CancellationToken cancellationToken)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(method, cancellationToken);
        }

        public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.FindAsync<TEntity>(id, cancellationToken);
        }

        public async Task<bool> IsExistByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Set<TEntity>().AnyAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<PaginateResponse<TEntity>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Set<TEntity>().AsNoTracking().OrderByDescending(x => x.CreatedDate);

            var entity = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            var totalCount = await query.CountAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PaginateResponse<TEntity>
            {
                Data = entity,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
        }
    }
}
