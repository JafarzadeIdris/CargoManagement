namespace CargoManagement.Application.Features.Package.GetPackageById
{
    public class GetPackageByIdQueryHandler(IRepository<PackageEntity> packageRepository, IMapper mapper) : IQueryHandler<GetPackageByIdQuery, GetPackageByIdResponse>
    {
        private readonly IRepository<PackageEntity> _packageRepository = packageRepository;
        private readonly IMapper _mapper = mapper;
        public async Task<Result<GetPackageByIdResponse, IApplicationError>> Handle(GetPackageByIdQuery request, CancellationToken cancellationToken)
        {
            var package = await _packageRepository.GetByIdAsync(request.Id, cancellationToken);
            if (package is null)
                return Result.Failure<GetPackageByIdResponse, IApplicationError>(ApplicationError.NotFound($"Package with the ID '{request.Id}' does not exist."));
            
            var responsePackage = _mapper.Map<GetPackageByIdResponse>(package);
            return Result.Success<GetPackageByIdResponse, IApplicationError>(responsePackage);
        }
    }
}
