using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Signup_form.DTOs;
using Signup_form.Models;
using Signup_form.Services.Interfaces;
using Signup_form.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Signup_form.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly JwtConfig _jwtConfig;
        public TokenService(IOptions<JwtConfig> options)
        {
            _jwtConfig = options.Value;
        }
        public string GenerateToken(LoginResponseDto user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Name, user.Name),
                // new Claim(ClaimTypes.Role, user.Role), // User dont have role property yet

                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwtConfig.SecretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtConfig.Issuer,
                audience: _jwtConfig.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtConfig.ExpiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
