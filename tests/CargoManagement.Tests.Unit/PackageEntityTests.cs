using CargoManagement.Domain.Entities;
using CargoManagement.Domain.Validation;
using FluentAssertions;

namespace CargoManagement.Domain.Tests.Entities
{
    public class PackageEntityTests
    {
        [Fact]
        public void Constructor_Should_Set_All_Properties_And_TrackingNumber()
        {
            // Arrange
            var weight = 5m;
            var length = 10m;
            var width = 20m;
            var height = 30m;
            var sender = "Ali Sender";
            var receiver = "Veli Receiver";
            var address = "Some address";

            // Act
            var package = new PackageEntity(
                weight,
                length,
                width,
                height,
                sender,
                receiver,
                address);

            // Assert
            package.Weight.Should().Be(weight);
            package.Length.Should().Be(length);
            package.Width.Should().Be(width);
            package.Height.Should().Be(height);

            package.SenderName.Should().Be(sender);
            package.ReceiverName.Should().Be(receiver);
            package.ReceiverAddress.Should().Be(address);

            package.TrackingNumber.Should().NotBeNullOrWhiteSpace();
            package.TrackingNumber.Should().StartWith("UR");
            package.TrackingNumber.Should().MatchRegex(@"^UR\d{8}$");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void SetWeight_Should_Throw_When_Not_Positive(decimal invalid)
        {
            var p = CreateValidPackage();

            Action act = () => p.SetWeight(invalid);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Weight must be greater than zero*");
        }

        [Theory]
        [InlineData(0, 10, 10)]
        [InlineData(-1, 10, 10)]
        [InlineData(10, 0, 10)]
        [InlineData(10, -1, 10)]
        [InlineData(10, 10, 0)]
        [InlineData(10, 10, -1)]
        public void SetDimensions_Should_Throw_When_Any_Not_Positive(
            decimal length, decimal width, decimal height)
        {
            var p = CreateValidPackage();

            Action act = () => p.SetDimensions(length, width, height);

            act.Should()
               .Throw<DomainValidationException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetSenderName_Should_Throw_When_Empty(string invalid)
        {
            var p = CreateValidPackage();

            Action act = () => p.SetSenderName(invalid);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Sender name cannot be empty*");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetReceiverName_Should_Throw_When_Empty(string invalid)
        {
            var p = CreateValidPackage();

            Action act = () => p.SetReceiverName(invalid);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Receiver name cannot be empty*");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetReceiverAddress_Should_Throw_When_Empty(string invalid)
        {
            var p = CreateValidPackage();

            Action act = () => p.SetReceiverAddress(invalid);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Receiver address cannot be empty*");
        }

        [Fact]
        public void SetManifestId_Should_Set_When_Valid()
        {
            var p = CreateValidPackage();
            var manifestId = Guid.NewGuid();

            p.SetManifestId(manifestId);

            p.ManifestId.Should().Be(manifestId);
        }

        [Fact]
        public void SetManifestId_Should_Throw_When_EmptyGuid()
        {
            var p = CreateValidPackage();

            Action act = () => p.SetManifestId(Guid.Empty);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*ManifestId cannot be empty*");
        }

        [Fact]
        public void SetManifestId_Should_Throw_When_Already_Assigned()
        {
            var p = CreateValidPackage();
            p.SetManifestId(Guid.NewGuid());

            Action act = () => p.SetManifestId(Guid.NewGuid());

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*already assigned*");
        }

        [Fact]
        public void SetTrackingNumber_Should_Throw_When_Already_Set()
        {
            var p = CreateValidPackage(); 

            Action act = () => p.SetTrackingNumber();

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Tracking number is already set*");
        }

        private PackageEntity CreateValidPackage()
        {
            return new PackageEntity(
                weight: 5m,
                length: 10m,
                width: 10m,
                height: 10m,
                senderName: "Sender",
                receiverName: "Receiver",
                receiverAddress: "Address");
        }
    }
}
