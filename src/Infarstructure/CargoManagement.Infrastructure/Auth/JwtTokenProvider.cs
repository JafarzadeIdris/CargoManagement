using CargoManagement.Application.Abstraction.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CargoManagement.Infrastructure.Auth
{
    public class JwtTokenProvider(IOptions<JwtOptions> options) : ITokenProvider
    {
        private readonly JwtOptions _options = options.Value;

        public string GenerateToken(Guid clientAppId, string clientId)
        {
            var claims = new List<Claim>
            {
                new("ClientId", clientId),
                new("ClientAppId", clientAppId.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
