namespace CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages
{
    public class GetFilteredPaginatedPackagesQueryHandler(IPackageRepository packageRepository, IMapper mapper) : IPaginateQueryHandler<GetFilteredPaginatedPackagesQuery, GetFilteredPaginatedPackagesResponse>
    {
        private readonly IPackageRepository _packageRepository = packageRepository;
        private readonly IMapper _mapper = mapper;
        public async Task<Result<PaginateResponse<GetFilteredPaginatedPackagesResponse>, IApplicationError>> Handle(GetFilteredPaginatedPackagesQuery request, CancellationToken cancellationToken)
        {
            var listOfPackage = await _packageRepository.GetFilteredPaginatedPackagesAsync(request, cancellationToken);
            var listOfPackageResponse = _mapper.Map<PaginateResponse<GetFilteredPaginatedPackagesResponse>>(listOfPackage);
            return Result.Success<PaginateResponse<GetFilteredPaginatedPackagesResponse>, IApplicationError>(listOfPackageResponse);
        }
    }
}
