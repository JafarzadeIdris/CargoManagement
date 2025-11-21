using CargoManagement.Application.Abstraction.Repository;
using CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages;
using CargoManagement.Domain.Entities;
using CargoManagement.Persistence.Filtering;

namespace CargoManagement.Persistence.Repositories
{
    public class PackageRepository(CargoManagementDbContext context) : IPackageRepository
    {
        private readonly CargoManagementDbContext _context = context;
        public async Task<PaginateResponse<PackageEntity>> GetFilteredPaginatedPackagesAsync(GetFilteredPaginatedPackagesQuery getFilteredPaginatedPackagesQuery, CancellationToken cancellationToken)
        {
            int pageNumber = getFilteredPaginatedPackagesQuery.PageNumber;
            int pageSize = getFilteredPaginatedPackagesQuery.PageSize;

            var expression = FilterExpressionBuilder.Build<PackageEntity, GetFilteredPaginatedPackagesQuery>(getFilteredPaginatedPackagesQuery);

            var query = _context.Packages.AsNoTracking().Where(expression).OrderByDescending(x => x.CreatedDate);

            var totalCount = await query.CountAsync(cancellationToken);

            var entity = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PaginateResponse<PackageEntity>
            {
                Data = entity,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
        }
    }
}
