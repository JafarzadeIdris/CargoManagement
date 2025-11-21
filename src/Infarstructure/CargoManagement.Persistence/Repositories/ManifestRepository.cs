using CargoManagement.Application.Abstraction.Repository;
using CargoManagement.Application.Features.Manifest.GetPaginatedManifests;
using CargoManagement.Domain.Entities;

namespace CargoManagement.Persistence.Repositories
{
    public class ManifestRepository(CargoManagementDbContext context):IManifestRepository
    {
        private readonly CargoManagementDbContext _context = context;

        public async Task<ManifestEntity?> GetManifestWithPackagesByIdAsync(Guid manifestId, CancellationToken cancellationToken)
        {
            return await _context.Manifests.Include(o => o.Packages).FirstOrDefaultAsync(o => o.Id == manifestId, cancellationToken);
        }

        public async Task<PaginateResponse<GetPaginatedManifestsResponse>> GetPaginationManifestAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var baseQuery = _context.Manifests.AsNoTracking();

            var query = baseQuery
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new GetPaginatedManifestsResponse
                {
                    Id = o.Id,
                    FlightNumber = o.FlightNumber,
                    ManifestNumber = o.ManifestNumber,
                    DepartureAirport = o.DepartureAirport,
                    ArrivalAirport = o.ArrivalAirport,
                    DepartureDate = o.DepartureDate,
                    TotalWeight = o.TotalWeight,
                    PackageCount = o.Packages.Count,
                });

            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var orders = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PaginateResponse<GetPaginatedManifestsResponse>
            {
                Data = orders,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
        }
    }
}
