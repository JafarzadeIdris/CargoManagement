using CargoManagement.Domain.Entities;
using CargoManagement.Domain.Validation;
using FluentAssertions;

namespace CargoManagement.Domain.Tests.Entities
{
    public class ManifestEntityTests
    {
        [Fact]
        public void Constructor_Should_Set_Properties_When_Valid()
        {
            // Arrange
            var flight = "J2001";
            var dep = "GYD";
            var arr = "IST";
            var date = new DateTime(2025, 1, 12);
            var totalWeight = 123.45m;

            // Act
            var manifest = new ManifestEntity(flight, dep, arr, date, totalWeight);

            // Assert
            manifest.FlightNumber.Should().Be(flight);
            manifest.DepartureAirport.Should().Be(dep.ToUpperInvariant());
            manifest.ArrivalAirport.Should().Be(arr.ToUpperInvariant());
            manifest.DepartureDate.Should().Be(date);
            manifest.TotalWeight.Should().Be(totalWeight);

            manifest.ManifestNumber.Should().NotBeNullOrWhiteSpace();
            manifest.ManifestNumber.Should().StartWith("AWB-");
        }

        [Fact]
        public void ManifestNumber_Should_Match_AWB_Format()
        {
            var manifest = new ManifestEntity(
                "J2001", "GYD", "IST",
                DateTime.UtcNow, 10m);

            manifest.ManifestNumber.Should().MatchRegex(@"^AWB-\d{8}-\d{4}$");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetFlightNumber_Should_Throw_When_Empty(string invalid)
        {
            var entity = new ManifestEntity("OK", "GYD", "IST", DateTime.UtcNow, 10m);

            Action act = () => entity.SetFlightNumber(invalid);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Flight number cannot be empty*");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("BA")]      
        [InlineData("BAKU")]    
        public void SetDepartureAirport_Should_Throw_When_Invalid(string invalid)
        {
            var entity = new ManifestEntity("OK", "GYD", "IST", DateTime.UtcNow, 10m);

            Action act = () => entity.SetDepartureAirport(invalid);

            act.Should()
               .Throw<DomainValidationException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("BA")]
        [InlineData("BAKU")]
        public void SetArrivalAirport_Should_Throw_When_Invalid(string invalid)
        {
            var entity = new ManifestEntity("OK", "GYD", "IST", DateTime.UtcNow, 10m);

            Action act = () => entity.SetArrivalAirport(invalid);

            act.Should()
               .Throw<DomainValidationException>();
        }

        [Fact]
        public void SetTotalWeight_Should_Throw_When_Negative()
        {
            var entity = new ManifestEntity("OK", "GYD", "IST", DateTime.UtcNow, 10m);

            Action act = () => entity.SetTotalWeight(-1m);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Total weight cannot be negative*");
        }

        [Fact]
        public void SetManifestNumber_Should_Throw_When_Already_Set()
        {
            var entity = new ManifestEntity("OK", "GYD", "IST", DateTime.UtcNow, 10m);

            Action act = () => entity.SetManifestNumber();

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*already set*");
        }
    }
}
