using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Hospital_Management.Service.Implementation
{
    public class JWTService      
    {
        private readonly IConfiguration configuration;

        public JWTService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string GenerateToken(int hospitalId, string email, string role)
        {
            var claims =
                new[]
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        hospitalId
                        .ToString()),

                    new Claim(
                        ClaimTypes.Email,
                        email),

                    new Claim(
                        ClaimTypes.Role,
                        role)
                };

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8
                    .GetBytes(
                        configuration
                        ["Jwt:Key"]));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms
                    .HmacSha256);

            var token =
                new JwtSecurityToken(
                    issuer:
                    configuration
                    ["Jwt:Issuer"],

                    audience:
                    configuration
                    ["Jwt:Audience"],

                    claims:
                    claims,

                    expires:
                    DateTime.UtcNow
                    .AddMinutes(
                        Convert.ToInt32(
                            configuration[
                            "Jwt:DurationInMinutes"])),

                    signingCredentials:
                    credentials
                );

            return new
                JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
