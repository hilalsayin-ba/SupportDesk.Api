using Microsoft.AspNetCore.Identity; // PasswordHasher için bu kütüphane gerekli
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SupportDeskDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(SupportDeskDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            // 1. Kullanıcıyı SADECE e-posta adresine göre veritabanından çekiyoruz
            var user = _context.Users.FirstOrDefault(u => u.Email == loginDto.Email);
            
            if (user == null)
                return Unauthorized(new { message = "Geçersiz e-posta veya şifre!" });

            // 2. Şifreyi PasswordHasher ile doğruluyoruz
            var passwordHasher = new PasswordHasher<User>();
            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);

            if (verificationResult != PasswordVerificationResult.Success)
                return Unauthorized(new { message = "Geçersiz e-posta veya şifre!" });

            // JWT Token üretimi
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(3),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new { Token = tokenString, User = user.FullName, Role = user.Role });
        }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        
        // Postman'deki istekle eşleşmesi için adını Password yaptık
        public string Password { get; set; } = string.Empty; 
    }
}