namespace CargoManagement.Application.Error
{
    public interface IApplicationError
    {
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }
    }
}
