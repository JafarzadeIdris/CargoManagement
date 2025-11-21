namespace CargoManagement.Application.Features.Manifest.GetManifestById
{
    public record GetManifestByIdResponse
    {
        public Guid Id { get;  set; }
        public string ManifestNumber { get;  set; }
        public string FlightNumber { get;  set; }
        public string DepartureAirport { get;  set; }
        public string ArrivalAirport { get;  set; }
        public DateTime DepartureDate { get;  set; }
        public decimal TotalWeight { get;  set; }
        public IReadOnlyCollection<PackageDetailsResponse> Packages { get;  set; }
    }
    public record PackageDetailsResponse
    {
        public Guid Id { get; set; }
        public decimal Weight { get;  set; }
        public decimal Length { get;  set; }
        public decimal Width { get;  set; }
        public decimal Height { get;  set; }

        public string SenderName { get;  set; }
        public string ReceiverName { get;  set; }
        public string ReceiverAddress { get;  set; }
        public string TrackingNumber { get;  set; }
    }
}
