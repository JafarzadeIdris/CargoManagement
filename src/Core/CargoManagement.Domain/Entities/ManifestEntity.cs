using CargoManagement.Domain.Common;
using CargoManagement.Domain.Validation;

namespace CargoManagement.Domain.Entities
{
    public class ManifestEntity : BaseEntity
    {
        public string ManifestNumber { get; private set; }  
        public string FlightNumber { get; private set; }
        public string DepartureAirport { get; private set; }
        public string ArrivalAirport { get; private set; }
        public DateTime DepartureDate { get; private set; }

        public decimal TotalWeight { get; private set; }

        public Guid CreatedByClientId { get; private set; }
        public ClientAppEntity CreatedByClient { get; private set; }

        public ICollection<PackageEntity> Packages { get; private set; }

        public ManifestEntity(
            string manifestNumber,
            string flightNumber,
            string departureAirport,
            string arrivalAirport,
            DateTime departureDate,
            decimal totalWeight,
            Guid createdByClientId)
        {
            Packages = new List<PackageEntity>();

            SetManifestNumber(manifestNumber);
            SetFlightNumber(flightNumber);
            SetDepartureAirport(departureAirport);
            SetArrivalAirport(arrivalAirport);
            SetDepartureDate(departureDate);
            SetTotalWeight(totalWeight);
            SetCreatedByClient(createdByClientId);
        }

        public void SetManifestNumber(string manifestNumber)
        {
            if (string.IsNullOrWhiteSpace(manifestNumber))
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(ManifestNumber),
                    "Manifest number cannot be empty.");

            ManifestNumber = manifestNumber;
        }

        public void SetFlightNumber(string flightNumber)
        {
            if (string.IsNullOrWhiteSpace(flightNumber))
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(FlightNumber),
                    "Flight number cannot be empty.");

            FlightNumber = flightNumber;
        }

        public void SetDepartureAirport(string departureAirport)
        {
            if (string.IsNullOrWhiteSpace(departureAirport))
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(DepartureAirport),
                    "Departure airport cannot be empty.");

            if (departureAirport.Length != 3)
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(DepartureAirport),
                    "Departure airport code must be 3 characters (IATA code).");

            DepartureAirport = departureAirport.ToUpperInvariant();
        }

        public void SetArrivalAirport(string arrivalAirport)
        {
            if (string.IsNullOrWhiteSpace(arrivalAirport))
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(ArrivalAirport),
                    "Arrival airport cannot be empty.");

            if (arrivalAirport.Length != 3)
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(ArrivalAirport),
                    "Arrival airport code must be 3 characters (IATA code).");

            ArrivalAirport = arrivalAirport.ToUpperInvariant();
        }

        public void SetDepartureDate(DateTime departureDate)
        {
            // Keçmiş tarixə blok qoymaq istəsən, burda eləyə bilərsən
            DepartureDate = departureDate;
        }

        public void SetTotalWeight(decimal totalWeight)
        {
            if (totalWeight < 0)
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(TotalWeight),
                    "Total weight cannot be negative.");

            TotalWeight = totalWeight;
        }

        public void SetCreatedByClient(Guid clientId)
        {
            if (clientId == Guid.Empty)
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(CreatedByClientId),
                    "CreatedByClientId cannot be empty.");

            CreatedByClientId = clientId;
        }
    }
}
