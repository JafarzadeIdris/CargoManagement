namespace CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages
{
    public record GetFilteredPaginatedPackagesResponse
    {
        public Guid Id { get; set; }
        public decimal Weight { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverAddress { get; set; }
        public string TrackingNumber { get; set; }
    }
}
