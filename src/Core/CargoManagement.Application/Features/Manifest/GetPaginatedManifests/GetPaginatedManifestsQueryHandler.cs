namespace CargoManagement.Application.Features.Manifest.GetPaginatedManifests
{
    public class GetPaginatedManifestsQueryHandler(IManifestRepository manifestRepository) : IPaginateQueryHandler<GetPaginatedManifestsQuery, GetPaginatedManifestsResponse>
    {
        private readonly IManifestRepository _manifestRepository = manifestRepository;
        public async Task<Result<PaginateResponse<GetPaginatedManifestsResponse>, IApplicationError>> Handle(GetPaginatedManifestsQuery request, CancellationToken cancellationToken)
        {
            var listOfManifest = await _manifestRepository.GetPaginationManifestAsync(request.PageNumber, request.PageSize, cancellationToken);
            return Result.Success<PaginateResponse<GetPaginatedManifestsResponse>, IApplicationError>(listOfManifest);
        }
    }
}
