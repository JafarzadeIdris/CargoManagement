using CargoManagement.Domain.Common;
using CargoManagement.Domain.Validation;
using System.Security.Cryptography;
using System.Text;

namespace CargoManagement.Domain.Entities
{
    public class PackageEntity : AuditableEntity
    {
        public decimal Weight { get; private set; }
        public decimal Length { get; private set; }
        public decimal Width { get; private set; }
        public decimal Height { get; private set; }

        public string SenderName { get; private set; }
        public string ReceiverName { get; private set; }
        public string ReceiverAddress { get; private set; }
        public string TrackingNumber { get; private set; }

        public Guid? ManifestId { get; private set; }
        public ManifestEntity? Manifest { get; private set; }

        public PackageEntity(
            decimal weight,
            decimal length,
            decimal width,
            decimal height,
            string senderName,
            string receiverName,
            string receiverAddress)
        {

            SetWeight(weight);
            SetDimensions(length, width, height);
            SetSenderName(senderName);
            SetReceiverName(receiverName);
            SetReceiverAddress(receiverAddress);
            SetTrackingNumber();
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
        public void SetManifestId(Guid manifestId)
        {

            if (manifestId == Guid.Empty)
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(ManifestId),
                    "ManifestId cannot be empty.");

            if (ManifestId != null)
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(ManifestId),
                    "Package is already assigned to a manifest.");

            ManifestId = manifestId;
        }
        public void SetTrackingNumber()
        {
            if(!string.IsNullOrWhiteSpace(TrackingNumber))
                throw new DomainValidationException(
                    nameof(PackageEntity),
                    nameof(TrackingNumber),
                    "Tracking number is already set.");

            var bytes = RandomNumberGenerator.GetBytes(8);
            var sb = new StringBuilder(10);
            sb.Append("UR");

            foreach (var b in bytes)
            {
                sb.Append((b % 10).ToString());         
            }

            TrackingNumber = sb.ToString();
        }
    }
}

