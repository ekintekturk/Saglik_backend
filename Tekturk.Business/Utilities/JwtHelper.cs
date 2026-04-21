using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Tekturk.Domain.Entities;
using Tekturk.Domain.Enums;

namespace Tekturk.Business.Utilities
{
    public class JwtHelper : ITokenHelper
    {
        private readonly IConfiguration _configuration;

        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreateToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecurityKey"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

           
            string displayName = "Değerli Kullanıcı";

            if (user.Role == UserRole.Doctor && user.Doctor != null)
            {
                // Doktor ise Unvanı ve Gerçek Adını birleştiriyoruz (Örn: Prof. Dr. Ekin Tektürk)
                displayName = $"{user.Doctor.Title} {user.Doctor.FullName}".Trim();
            }
            else if (user.Role == UserRole.Patient && user.Patient != null)
            {
                // Hasta ise kendi tablosundan FullName çekiliyor
                displayName = user.Patient.FullName;
            }
            else if (user.Role == UserRole.Admin)
            {
                // Adminlerin genelde ayrı profili olmaz
                displayName = "Sistem Yöneticisi";
            }

            // UI-Avatars hala çalışsın, gerçek isme göre resim üretsin 
            var avatarUrl = $"https://ui-avatars.com/api/?name={displayName}&background=0D8ABC&color=fff&rounded=true";
            // ---------------------------------------------------------------------

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                
                
                new Claim(ClaimTypes.Name, displayName),
                new Claim("ProfileImageUrl", avatarUrl)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}