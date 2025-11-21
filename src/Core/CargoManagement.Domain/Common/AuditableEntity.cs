namespace CargoManagement.Domain.Common
{
    public abstract class AuditableEntity : BaseEntity
    {
        public Guid CreatedByClientId { get; set; }
    }
}
