namespace CargoManagement.Application.Features.Manifest.GetManifestById
{
    public record GetManifestByIdQuery(Guid Id):IQuery<GetManifestByIdResponse>
    {
    }
}
