using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VendingAPI.Models;

namespace VendingAPI.Services
{
    public class JwtService(IOptions<AuthSettings> options)
    {
        public string GenerateToken(Пользователь пользователь)
        {
            var claims = new List<Claim>
            {
                new Claim("email", пользователь.ЭлектроннаяПочта)
            };

            var jwtToken = new JwtSecurityToken(
                expires: DateTime.UtcNow.Add(options.Value.Expires),
                claims: claims,
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.SecretKey)),
                    SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}
