namespace CargoManagement.Application.Features.Manifest.GetPaginatedManifests
{
    public record GetPaginatedManifestsQuery : IPaginateQuery<GetPaginatedManifestsResponse>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
