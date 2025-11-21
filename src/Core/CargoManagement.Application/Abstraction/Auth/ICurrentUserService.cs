namespace CargoManagement.Application.Abstraction.Auth
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
    }
}
