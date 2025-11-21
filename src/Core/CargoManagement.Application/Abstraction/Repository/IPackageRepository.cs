using CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages;

namespace CargoManagement.Application.Abstraction.Repository
{
    public interface IPackageRepository
    {
        Task<PaginateResponse<PackageEntity>> GetFilteredPaginatedPackagesAsync(GetFilteredPaginatedPackagesQuery getFilteredPaginatedPackagesQuery, CancellationToken cancellationToken);
    }
}
