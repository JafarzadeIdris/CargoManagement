using CargoManagement.Application.Features.Manifest.GetManifestById;
using CargoManagement.Application.Features.Package.CreatePackage;
using CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages;
using CargoManagement.Application.Features.Package.GetPackageById;

namespace CargoManagement.Application.MapperProfiles
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap(typeof(PaginateResponse<>), typeof(PaginateResponse<>));

            CreateMap<CreatePackageCommand, PackageEntity>();
            CreateMap<PackageEntity, GetPackageByIdResponse>();
            CreateMap<PackageEntity, GetFilteredPaginatedPackagesResponse>();
            CreateMap<PackageEntity, PackageDetailsResponse>();


            CreateMap<ManifestEntity, GetManifestByIdResponse>();
        }
    }
}
