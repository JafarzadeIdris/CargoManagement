using CargoManagement.Domain.Common;
using CargoManagement.Domain.Validation;
using System.Security.Cryptography;

namespace CargoManagement.Domain.Entities
{
    public class ManifestEntity : AuditableEntity
    {
        public string ManifestNumber { get; private set; }  
        public string FlightNumber { get; private set; }
        public string DepartureAirport { get; private set; }
        public string ArrivalAirport { get; private set; }
        public DateTime DepartureDate { get; private set; }

        public decimal TotalWeight { get; private set; }

        public ICollection<PackageEntity> Packages { get; private set; }

        public ManifestEntity(
           
            string flightNumber,
            string departureAirport,
            string arrivalAirport,
            DateTime departureDate,
            decimal totalWeight)
        {
            Packages = new List<PackageEntity>();

            SetManifestNumber();
            SetFlightNumber(flightNumber);
            SetDepartureAirport(departureAirport);
            SetArrivalAirport(arrivalAirport);
            SetDepartureDate(departureDate);
            SetTotalWeight(totalWeight);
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

        public void SetManifestNumber()
        {
            if (!string.IsNullOrWhiteSpace(ManifestNumber))
                throw new DomainValidationException(
                    nameof(ManifestEntity),
                    nameof(ManifestNumber),
                    "ManifestNumber number is already set.");

            var datePart = DateTime.Now.ToString("yyyyMMdd");

            var randomPart = RandomNumberGenerator.GetInt32(0, 10000).ToString("D4");

            ManifestNumber = $"AWB-{datePart}-{randomPart}";
        }
    }
}
