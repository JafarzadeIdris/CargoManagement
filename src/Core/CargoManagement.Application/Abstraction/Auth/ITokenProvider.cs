namespace CargoManagement.Application.Abstraction.Auth
{
    public interface ITokenProvider
    {
        string GenerateToken(Guid clientAppId, string clientId);
    }
}
