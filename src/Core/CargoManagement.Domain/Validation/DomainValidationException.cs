namespace CargoManagement.Domain.Validation
{
    public class DomainValidationException : Exception
    {
        public string? ModelName { get; }
        public string? PropertyName { get; }


        public DomainValidationException(string message)
            : base(message)
        {
        }

        public DomainValidationException(string modelName, string propertyName, string message)
            : base(message)
        {
            ModelName = modelName;
            PropertyName = propertyName;
        }
    }
}
