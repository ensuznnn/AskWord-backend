using AskMeBackend.Application.Abstractions.Token;
using AskMeBackend.Application.DTOs.Token;
using AskMeBackend.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AskMeBackend.Infrastructure.Services.Token
{
    public class TokenHandler : ITokenHandler
    {
        private readonly IConfiguration _configuration;

        public TokenHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TokenDto CreateAccessToken(int accessSeconds, int refreshSeconds, AppUser user)
        {
            var key = Encoding.UTF8.GetBytes(_configuration["Token:SecurityKey"] ?? throw new InvalidOperationException("Token:SecurityKey missing"));
            if (key.Length < 16) throw new InvalidOperationException("Token SecurityKey must be at least 16 characters");

            var securityKey = new SymmetricSecurityKey(key);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var accessExpiration = DateTime.UtcNow.AddSeconds(accessSeconds);
            var refreshExpiration = DateTime.UtcNow.AddSeconds(refreshSeconds);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var jwt = new JwtSecurityToken(
                issuer: _configuration["Token:Issuer"],
                audience: _configuration["Token:Audience"],
                claims: claims,
                expires: accessExpiration,
                signingCredentials: credentials
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);
            var refreshToken = CreateRefreshToken();

            return new TokenDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiration = accessExpiration,
                RefreshTokenExpiration = refreshExpiration
            };
        }

        public string CreateRefreshToken()
        {
            var number = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(number);
            return Convert.ToBase64String(number);
        }
    }
}