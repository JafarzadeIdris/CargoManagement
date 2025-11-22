using CargoManagement.Domain.Common;
using CargoManagement.Domain.Validation;

namespace CargoManagement.Domain.Entities
{
    public class ClientAppEntity : BaseEntity
    {
        public string Name { get; private set; }
        public string ClientId { get; private set; }
        public string ClientSecretHash { get; private set; }
        public bool IsActive { get; private set; }

        public ClientAppEntity(string name, string clientId, bool isActive = true)
        {
            SetName(name);
            SetClientId(clientId);
            SetIsActive(isActive);
        }

        public ClientAppEntity(string name, string clientId, string clientSecretHash, bool isActive = true)
        {
            SetName(name);
            SetClientId(clientId);
            SetClientSecretHash(clientSecretHash);
            SetIsActive(isActive);
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException(
                    nameof(ClientAppEntity),
                    nameof(Name),
                    "Client name cannot be empty.");

            if (name.Length < 2)
                throw new DomainValidationException(
                    nameof(ClientAppEntity),
                    nameof(Name),
                    "Client name must be at least 2 characters.");

            Name = name;
        }

        public void SetClientId(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                throw new DomainValidationException(
                    nameof(ClientAppEntity),
                    nameof(ClientId),
                    "ClientId cannot be empty.");

            ClientId = clientId;
        }

        public void SetClientSecretHash(string clientSecretHash)
        {
            if (string.IsNullOrWhiteSpace(clientSecretHash))
                throw new DomainValidationException(
                    nameof(ClientAppEntity),
                    nameof(ClientSecretHash),
                    "ClientSecretHash cannot be empty.");

            ClientSecretHash = clientSecretHash;
        }

        public void SetIsActive(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
