using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Prime_Children.Data.Resources;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class JwtTokenRepository : IJwtTokenRepository
    {
        private readonly JwtSettings _settings;
        public JwtTokenRepository(IOptions<JwtSettings> options)
        {
            _settings = options.Value;
        }
        public string GenerateToken(Person user,string role)
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.NameAr),
            new Claim(JwtRegisteredClaimNames.PhoneNumber, user.PhoneNumber),
            new Claim(ClaimTypes.Role, role)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_settings.Secret));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_settings.ExpiryDays),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
