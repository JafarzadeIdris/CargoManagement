
namespace CargoManagement.Application.Features.Auth.GenerateToken
{
    public record GenerateTokenCommand(string ClientId, string ClientSecret):ICommand<string>
    {
    }
}
