using CargoManagement.Application.Abstractions.Repository;

namespace CargoManagement.Application.Features.Manifest.CreateManifest
{
    public class CreateManifestCommandHandler(IRepository<ManifestEntity> manifestRepository, IUnitOfWork unitOfWork, IRepository<PackageEntity> packageRepository) : ICommandHandler<CreateManifestCommand, Unit>
    {
        private readonly IRepository<ManifestEntity> _manifestRepository = manifestRepository;
        private readonly IRepository<PackageEntity> _packageRepository = packageRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<Unit, IApplicationError>> Handle(CreateManifestCommand request, CancellationToken cancellationToken)
        {
            var packageIds = request.PackageIds.Distinct();

            var packages = await _packageRepository
            .GetAllAsync(p => packageIds.Contains(p.Id), cancellationToken);

            var packageDictionary = packages.ToDictionary(p => p.Id, p => p);

            var missingIds = packageIds.Except(packageDictionary.Keys);
            if (missingIds.Any())
            {
                var missingText = string.Join(", ", missingIds);
                return Result.Failure<Unit, IApplicationError>(ApplicationError.NotFound($"Packages with the following IDs were not found: {missingText}"));
            }

            var alreadyAssigned = packageDictionary.Values.Where(p => p.ManifestId != null);
            if (alreadyAssigned.Any())
            {
                var assignedText = string.Join(", ", alreadyAssigned.Select(x => x.Id));
                return Result.Failure<Unit, IApplicationError>(ApplicationError.Validation($"The following packages are already assigned to a manifest: {assignedText}"));
            }

            var totalWeight = packages.Sum(p => p.Weight);

            var manifest = new ManifestEntity(request.FlightNumber, request.DepartureAirport, request.ArrivalAirport, request.DepartureDate, totalWeight);

            foreach (var id in packageIds)
            {
                var package = packageDictionary[id];
                package.SetManifestId(manifest.Id);
            }

            await _manifestRepository.AddAsync(manifest, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success<Unit, IApplicationError>(Unit.Value);
        }
    }
}
