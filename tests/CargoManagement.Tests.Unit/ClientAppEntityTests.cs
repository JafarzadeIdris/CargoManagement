using CargoManagement.Domain.Entities;
using CargoManagement.Domain.Validation;
using FluentAssertions;

namespace CargoManagement.Domain.Tests.Entities
{
    public class ClientAppEntityTests
    {
        [Fact]
        public void Constructor_Should_Set_Properties_When_Valid_Data()
        {
            // Arrange
            var name = "Test Client";
            var clientId = "TestClientId";
            var secret = "SecretHash";
            var isActive = true;

            // Act
            var entity = new ClientAppEntity(name, clientId, secret, isActive);

            // Assert
            entity.Name.Should().Be(name);
            entity.ClientId.Should().Be(clientId);
            entity.ClientSecretHash.Should().Be(secret);
            entity.IsActive.Should().BeTrue();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetName_Should_Throw_When_Empty(string invalidName)
        {
            var entity = new ClientAppEntity("Ok", "id", "hash");

            Action act = () => entity.SetName(invalidName);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*Client name cannot be empty*");
        }

        [Fact]
        public void SetName_Should_Throw_When_Less_Than_2_Characters()
        {
            var entity = new ClientAppEntity("Ok", "id", "hash");

            Action act = () => entity.SetName("A");

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*at least 2 characters*");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetClientId_Should_Throw_When_Empty(string invalidId)
        {
            var entity = new ClientAppEntity("Ok", "id", "hash");

            Action act = () => entity.SetClientId(invalidId);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*ClientId cannot be empty*");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void SetClientSecretHash_Should_Throw_When_Empty(string invalidSecret)
        {
            var entity = new ClientAppEntity("Ok", "id", "hash");

            Action act = () => entity.SetClientSecretHash(invalidSecret);

            act.Should()
               .Throw<DomainValidationException>()
               .WithMessage("*ClientSecretHash cannot be empty*");
        }

        [Fact]
        public void SetIsActive_Should_Update_Value()
        {
            var entity = new ClientAppEntity("Ok", "id", "hash");

            entity.SetIsActive(false);

            entity.IsActive.Should().BeFalse();
        }
    }
}
