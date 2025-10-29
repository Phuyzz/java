using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MathBridge.Api.Services
{
    public interface IJwtService { string Generate(Guid userId, string role); }

    public class JwtService : IJwtService
    {
        private readonly IConfiguration _cfg;
        public JwtService(IConfiguration cfg) { _cfg = cfg; }

        public string Generate(Guid userId, string role)
        {
            var secret = _cfg["JWT_SECRET"] ?? "dev-secret";
            var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: new[] { new Claim("sub", userId.ToString()), new Claim("role", role) },
                expires: DateTime.UtcNow.AddHours(6),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
