using CargoManagement.Domain.Common;
using CargoManagement.Domain.Validation;

namespace CargoManagement.Domain.Entities
{
    public class PackageEntity : BaseEntity
    {
        public decimal Weight { get; private set; }
        public decimal Length { get; private set; }
        public decimal Width { get; private set; }
        public decimal Height { get; private set; }

        public string SenderName { get; private set; }
        public string ReceiverName { get; private set; }
        public string ReceiverAddress { get; private set; }

        public string TrackingNumber { get; private set; }

        public Guid CreatedByClientId { get; private set; }
        public ClientAppEntity CreatedByClient { get; private set; }

        public int? ManifestId { get; private set; }
        public ManifestEntity? Manifest { get; private set; }

        public PackageEntity(
            decimal weight,
            decimal length,
            decimal width,
            decimal height,
            string senderName,
            string receiverName,
            string receiverAddress,
            string trackingNumber,
            Guid createdByClientId)
        {

            SetWeight(weight);
            SetDimensions(length, width, height);
            SetSenderName(senderName);
            SetReceiverName(receiverName);
            SetReceiverAddress(receiverAddress);
            SetTrackingNumber(trackingNumber);
            SetCreatedByClient(createdByClientId);
        }

        public void SetWeight(decimal weight)
        {
            if (weight <= 0)
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(Weight),
                    "Weight must be greater than zero.");

            Weight = weight;
        }

        public void SetDimensions(decimal length, decimal width, decimal height)
        {
            if (length <= 0)
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(Length),
                    "Length must be greater than zero.");

            if (width <= 0)
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(Width),
                    "Width must be greater than zero.");

            if (height <= 0)
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(Height),
                    "Height must be greater than zero.");

            Length = length;
            Width = width;
            Height = height;
        }

        public void SetSenderName(string senderName)
        {
            if (string.IsNullOrWhiteSpace(senderName))
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(SenderName),
                    "Sender name cannot be empty.");

            SenderName = senderName;
        }

        public void SetReceiverName(string receiverName)
        {
            if (string.IsNullOrWhiteSpace(receiverName))
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(ReceiverName),
                    "Receiver name cannot be empty.");

            ReceiverName = receiverName;
        }

        public void SetReceiverAddress(string receiverAddress)
        {
            if (string.IsNullOrWhiteSpace(receiverAddress))
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(ReceiverAddress),
                    "Receiver address cannot be empty.");

            ReceiverAddress = receiverAddress;
        }

        public void SetTrackingNumber(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(TrackingNumber),
                    "Tracking number cannot be empty.");

            // Əgər istəsən format-check də eləyə bilərsən (məs: UR + 8 rəqəm)

            TrackingNumber = trackingNumber;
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

