namespace CargoManagement.Application.Features.Manifest.GetPaginatedManifests
{
    public record GetPaginatedManifestsResponse
    {
        public Guid Id { get; set; }
        public string ManifestNumber { get; set; }
        public string FlightNumber { get; set; }
        public string DepartureAirport { get; set; }
        public string ArrivalAirport { get; set; }
        public DateTime DepartureDate { get; set; }
        public decimal TotalWeight { get; set; }
        public int PackageCount { get; set; }
    }
}
