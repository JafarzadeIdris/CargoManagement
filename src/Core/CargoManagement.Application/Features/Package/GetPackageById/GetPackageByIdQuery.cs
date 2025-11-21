
namespace CargoManagement.Application.Features.Package.GetPackageById
{
    public record GetPackageByIdQuery(Guid Id):IQuery<GetPackageByIdResponse>
    {
    }
}
