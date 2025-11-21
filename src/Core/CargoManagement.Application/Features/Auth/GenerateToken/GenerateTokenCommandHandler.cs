using CargoManagement.Application.Abstraction.Auth;
using CargoManagement.Application.Abstraction.Repository;
using CargoManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CargoManagement.Application.Features.Auth.GenerateToken
{
    public class GenerateTokenCommandHandler(IRepository<ClientAppEntity> clientAppRepository, IPasswordHasher<ClientAppEntity> passwordHasher, ITokenProvider tokenProvider) : ICommandHandler<GenerateTokenCommand, string>
    {
        private readonly IRepository<ClientAppEntity> _clientAppRepository = clientAppRepository;
        private readonly IPasswordHasher<ClientAppEntity> _passwordHasher = passwordHasher;
        private readonly ITokenProvider _tokenProvider = tokenProvider;
        public async Task<Result<string, IApplicationError>> Handle(GenerateTokenCommand request, CancellationToken cancellationToken)
        {
            var client = await _clientAppRepository.GetAsync(x => x.ClientId == request.ClientId, cancellationToken);
            if (client is null)
                return Result.Failure<string, IApplicationError>(ApplicationError.NotFound($"Client with the ClientId '{request.ClientId}' does not exist."));
            if (!client.IsActive)
                return Result.Failure<string, IApplicationError>(ApplicationError.Validation($"Client with the ClientId '{request.ClientId}' is not active."));

            var verificationResult = _passwordHasher.VerifyHashedPassword(client, client.ClientSecretHash, request.ClientSecret);
            if (verificationResult == PasswordVerificationResult.Failed)
                return Result.Failure<string, IApplicationError>(ApplicationError.InvalidCredentials());

            string token = _tokenProvider.GenerateToken(client.Id, client.ClientId);
            return Result.Success<string, IApplicationError>(token);
        }
    }
}
