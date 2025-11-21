using CargoManagement.Application.Abstractions.Repository;

namespace CargoManagement.Application.Features.Package.CreatePackage
{
    public class CreatePackageCommandHandler(IRepository<PackageEntity> packageRepository, IMapper mapper, IUnitOfWork unitOfWork) : ICommandHandler<CreatePackageCommand, Unit>
    {
        private readonly IRepository<PackageEntity> _packageRepository = packageRepository;
        private readonly IMapper _mapper = mapper;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<Unit, IApplicationError>> Handle(CreatePackageCommand request, CancellationToken cancellationToken)
        {
            var packageEntity = _mapper.Map<PackageEntity>(request);
            await _packageRepository.AddAsync(packageEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success<Unit, IApplicationError>(Unit.Value);
        }
    }
}
