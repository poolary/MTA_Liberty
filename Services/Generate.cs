using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Mta_Project.UsersMta;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Mta_Project.Services
{
    public class JwtService
    {
        private readonly string _privateKey;
        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _privateKey = jwtSettings.Value.PrivateKey;
        }

        public string generate(int id)
        {
            var user = new UsersEntity();
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_privateKey));
            var credential = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);
            var header = new JwtHeader(credential);

            var claims = new[] {
            new Claim ("Id", id.ToString()),
            new Claim(ClaimTypes.Role, "user"),
            new Claim(ClaimTypes.Role, "admin")        };

            var payload = new JwtPayload( 
                issuer: null, 
                audience: null, 
                claims, 
                null,
                DateTime.UtcNow.AddDays(1)
                );
            var securityToken = new JwtSecurityToken(header, payload);

            return new JwtSecurityTokenHandler().WriteToken(securityToken);
        }

        //public JwtSecurityToken Verify(string jwt)
        public ClaimsPrincipal Verify(string jwt)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_privateKey);
            var principal = tokenHandler.ValidateToken(jwt, new TokenValidationParameters
            {
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuerSigningKey = true,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return principal;
        }
    }
}