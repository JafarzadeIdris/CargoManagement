namespace CargoManagement.Application.Features.Manifest.CreateManifest
{
    public record CreateManifestCommand(string FlightNumber, string DepartureAirport, string ArrivalAirport, DateTime DepartureDate,List<Guid> PackageIds)
        : ICommand<Unit>
    {

    }
}
