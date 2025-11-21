using FluentValidation;

namespace CargoManagement.Application.Features.Manifest.CreateManifest
{
    public class CreateManifestCommandValidator : AbstractValidator<CreateManifestCommand>
    {
        public CreateManifestCommandValidator()
        {
            RuleFor(x => x.FlightNumber)
                .NotEmpty().WithMessage("Flight number is required.");

            RuleFor(x => x.DepartureAirport)
                .NotEmpty().WithMessage("Departure airport is required.")
                .Length(3).WithMessage("Departure airport code must be 3 characters (IATA code).")
                .Matches("^[A-Za-z]{3}$").WithMessage("Departure airport code must contain only letters.");

            RuleFor(x => x.ArrivalAirport)
                .NotEmpty().WithMessage("Arrival airport is required.")
                .Length(3).WithMessage("Arrival airport code must be 3 characters (IATA code).")
                .Matches("^[A-Za-z]{3}$").WithMessage("Arrival airport code must contain only letters.");

            RuleFor(x => x.DepartureDate)
                .NotEmpty().WithMessage("Departure date is required.");

            RuleFor(x => x.PackageIds)
              .NotNull().WithMessage("PackageIds cannot be null.")
              .Must(list => list.Count > 0).WithMessage("At least one package must be selected.");

            RuleForEach(x => x.PackageIds)
                .Must(id => id != Guid.Empty)
                .WithMessage("PackageId cannot be an empty GUID.");
        }
    }
}
