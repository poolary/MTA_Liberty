using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MTA_BackEnd.UsersMta;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace MTA_BackEnd.Services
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
            var symmetricSecurityKey =  new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_privateKey));
            var credential = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);
            var header = new JwtHeader(credential);

            var payload = new JwtPayload(id.ToString(), null, null, null, DateTime.Today.AddDays(1));
            var securityToken = new JwtSecurityToken(header, payload);

            return new JwtSecurityTokenHandler().WriteToken(securityToken);
        }

        public JwtSecurityToken Verify(string jwt) 
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_privateKey);
            tokenHandler.ValidateToken(jwt, new TokenValidationParameters{
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuerSigningKey = true,
                ValidateIssuer = false,
                ValidateAudience = false
            }, out SecurityToken validatedToken);

            return (JwtSecurityToken)validatedToken;
        }
    }
}