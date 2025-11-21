namespace CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages
{
    public record GetFilteredPaginatedPackagesQuery(
        string? SenderName, 
        string? ReceiverName,
        string? TrackingNumber,
        string? ReceiverAddress) 
        : IPaginateQuery<GetFilteredPaginatedPackagesResponse>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
