using KampusDuyuruSistemi.Application;
using KampusDuyuruSistemi.Domain;
using KampusDuyuruSistemi.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KampusDuyuruSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly AnnouncementService _announcementService;

        public AuthController(AppDbContext context, IConfiguration configuration, AnnouncementService announcementService)
        {
            _context = context;
            _configuration = configuration;
            _announcementService = announcementService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(dto.Role))
                return BadRequest(new { message = "Tüm alanlar zorunludur." });

            var existing = _context.Users.FirstOrDefault(u => u.Email == dto.Email);
            if (existing != null)
                return BadRequest(new { message = "Bu email ile kayıtlı kullanıcı zaten mevcut." });

            User user;
            string roleLower = dto.Role.ToLower();

            if (roleLower == "student")
                user = new Student(dto.Name, dto.Email);
            else if (roleLower == "teacher")
                user = new Teacher(dto.Name, dto.Email);
            else if (roleLower == "admin")
                user = new Admin(dto.Name, dto.Email);
            else
                return BadRequest(new { message = "Geçersiz kullanıcı türü." });

            user.Password = dto.Password;

            _context.Users.Add(user);
            _context.SaveChanges();

            if (user is Student student)
                _announcementService.AddObserver(student);
            else if (user is Teacher teacher)
                _announcementService.AddObserver(teacher);

            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Yeni kullanıcı kayıt oldu: {user.Email} ({user.Role})");

            return Ok(new { message = "Kayıt başarıyla tamamlandı." });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return BadRequest(new { message = "Email ve şifre zorunludur." });

            var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password);

            if (user == null)
            {
                Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Başarısız giriş denemesi: {dto.Email}");
                return Unauthorized(new { message = "Kullanıcı bulunamadı. Lütfen kayıt olunuz." });
            }

            var token = GenerateToken(user);

            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Kullanıcı giriş yaptı: {user.Email} ({user.Role})");

            return Ok(new
            {
                token,
                role = user.Role,
                name = user.Name,
                email = user.Email,
                id = user.Id
            });
        }

        private string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Name, user.Name)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class RegisterDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}