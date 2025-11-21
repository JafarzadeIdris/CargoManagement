using CargoManagement.Application.Features.Manifest.GetPaginatedManifests;

namespace CargoManagement.Application.Abstraction.Repository
{
    public interface IManifestRepository
    {
        Task<ManifestEntity?> GetManifestWithPackagesByIdAsync(Guid manifestId, CancellationToken cancellationToken);
        Task<PaginateResponse<GetPaginatedManifestsResponse>> GetPaginationManifestAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    }
}
