using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApi.DTOS;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;

        public AuthController(IConfiguration configuration, IUserService userService)
        {
            _configuration = configuration;
            _userService = userService;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestModel request)
        {
            // 1. KİMLİK KONTROLÜ (Şimdilik test için statik, sonra veritabanına bağlayacağız)
            // Normalde burada var user = _userService.TGetByEmail(request.Email); şifre kontrolü vs. yapılır.
            if (request.Email == "turnike@belbim.com" && request.Password == "123456")
            {
                // 2. BİLETİ (TOKEN) ÜRETMEK İÇİN GEREKLİ MALZEMELERİ HAZIRLA
                var issuer = _configuration["Jwt:Issuer"];
                var audience = _configuration["Jwt:Audience"];
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

                // 3. KULLANICI BİLGİLERİNİ (CLAIMS) BİLETE YAZ
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, "999"), // Örnek Cihaz/Kullanıcı ID
                    new Claim(ClaimTypes.Email, request.Email),
                    new Claim(ClaimTypes.Role, "TurnikeDevice") // Rolü Turnike Cihazı
                };

                // 4. BİLETİ MÜHÜRLE (SymmetricSecurityKey ve HmacSha256)
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:ExpireMinutes"])),
                    Issuer = issuer,
                    Audience = audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                // 5. BİLETİ BAS VE MÜŞTERİYE VER!
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var jwtString = tokenHandler.WriteToken(token);

                return Ok(new { Token = jwtString, Message = "Giriş Başarılı, Biletiniz Kesildi!" });
            }

            // Kimlik yanlışsa kapıdan kov
            return Unauthorized(new { Message = "Hatalı E-Posta veya Şifre!" });
        }
    }
}
