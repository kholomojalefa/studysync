using Microsoft.IdentityModel.Tokens;
using StudySync.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudySync.Services
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }   

        public string GenerateToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"]!;
            var issuer = jwtSettings["Issuer"]!;
            var audience = jwtSettings["Audience"]!;
            var expireInDays = int.Parse(jwtSettings["ExpireInDays"]!);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //claims - datda baked into the token
            var claims = new[] 
            { 
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),           
                new Claim(JwtRegisteredClaimNames.Email, user.Email),           
                new Claim(JwtRegisteredClaimNames.Name, user.Name),           
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),           
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(expireInDays),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
