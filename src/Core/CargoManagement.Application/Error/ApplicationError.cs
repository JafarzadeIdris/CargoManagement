namespace CargoManagement.Application.Error
{
    public class ApplicationError : IApplicationError
    {
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }

        public static ApplicationError NotFound(string? error = null)
        {
            var errors = string.IsNullOrWhiteSpace(error) ? null : new List<string> { error };
            return new ApplicationError("NotFound", errors);
        }
        public static ApplicationError Validation(string? error = null)
        {
            var errors = string.IsNullOrWhiteSpace(error) ? null : new List<string> { error };
            return new ApplicationError("Validation error", errors);
        }
        public static ApplicationError InvalidCredentials(string? detail = null)
        {
            var errors = string.IsNullOrWhiteSpace(detail)
                ? new List<string> { "Invalid Client or ClientSecret." }
                : new List<string> { detail };
            return new ApplicationError("InvalidCredentials", errors);
        }

        private ApplicationError(string? message, List<string>? errors = null)
        {
            Message = message;
            Errors = errors ?? new List<string>();
        }
    }
}
