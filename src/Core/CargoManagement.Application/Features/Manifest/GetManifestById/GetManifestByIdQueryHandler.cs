namespace CargoManagement.Application.Features.Manifest.GetManifestById
{
    public class GetManifestByIdQueryHandler(IManifestRepository manifestRepository, IMapper mapper) : IQueryHandler<GetManifestByIdQuery, GetManifestByIdResponse>
    {
        private readonly IManifestRepository _manifestRepository = manifestRepository;
        private readonly IMapper _mapper = mapper;
        public async Task<Result<GetManifestByIdResponse, IApplicationError>> Handle(GetManifestByIdQuery request, CancellationToken cancellationToken)
        {
            var manifest = await _manifestRepository.GetManifestWithPackagesByIdAsync(request.Id, cancellationToken);
            if (manifest is null)
                return Result.Failure<GetManifestByIdResponse, IApplicationError>(ApplicationError.NotFound($"manifest with the ID '{request.Id}' does not exist."));

            var responseManifest = _mapper.Map<GetManifestByIdResponse>(manifest);
            return Result.Success<GetManifestByIdResponse, IApplicationError>(responseManifest);
        }
    }
}
