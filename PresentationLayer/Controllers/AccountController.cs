using AutoMapper;
using BCrypt.Net;
using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using BusinessLayer.ValidationRules;
using EntitiyLayer.Entities;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MimeKit;
using MimeKit;
using PresentationLayer.Models;
using System.Security.Claims;


namespace PresentationLayer.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        public AccountController(IUserService userService, IMapper mapper, IEmailService emailService)
        {
            _userService = userService;
            _mapper = mapper;
            _emailService = emailService;
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                // Rolünü kontrol et ve ait olduğu Dashboard'a geri fırlat
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                if (userRole == "Admin")
                {
                    return RedirectToAction("Index", "AdminDashboard", new { area = "Admin" });
                }
                else if(userRole == "TransferApprover")
                {
                    return RedirectToAction("Index", "TransferApproval", new { area = "Admin" });
                }

                return RedirectToAction("Index", "Dashboard");
            }
            var model = new AccountViewModel
            {
                RegisterDto = new UserRegisterDto(),
                LoginDto = new UserLoginDto()
            };
            return View(model);
        }
        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("AuthLimiter")]
        public IActionResult Register(AccountViewModel model)
        {
            var validator = new UserRegisterValidator();
            var result = validator.Validate(model.RegisterDto);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    // .NET'in kendi hata kutusuna (ModelState) hataları gönderiyoruz
                    ModelState.AddModelError("RegisterDto." + error.PropertyName, error.ErrorMessage);
                }
                return View("Index", model); // Kullanıcıyı formda tut, hataları göster
            }
            var user = _mapper.Map<User>(model.RegisterDto);
            user.IsActive = true;
            user.RoleId = 2;
            _userService.TAdd(user);
            return RedirectToAction("Index");
        }
        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> Login(AccountViewModel model)
        {
            var validator = new UserLoginValidator();
            var result = validator.Validate(model.LoginDto);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("LoginDto." + error.PropertyName, error.ErrorMessage);
                }
                return View("Index", model);
            }
            var user = _userService.TGetByInput(model.LoginDto.Input);
            if (user != null && user.IsActive == false)
            {
                ModelState.AddModelError("", "Hesabınız aktif değil. Lütfen yönetici ile iletişime geçin.");
                return View("Index", model);
            }
            if (user != null && BCrypt.Net.BCrypt.Verify(model.LoginDto.Password, user.Password))
            {
                // KULLANICIYI TANITMA (Claims oluşturma)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.FirstName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim("IdentitiyNumber", user.IdentityNumber),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role,user.Role.RoleName)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
                if (user.Role.RoleName == "Admin")
                {
                    return RedirectToAction("Index", "AdminDashboard", new { area = "Admin" });
                }
                else if(user.Role.RoleName== "TransferApprover")
                {
                    return RedirectToAction("Index", "TransferApproval", new { area = "Admin" });

                }
                return RedirectToAction("Index", "Dashboard");
            }
            ModelState.AddModelError("", "Kullanıcı bilgisi veya şifre hatalı.");
            return View("Index", model);
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            // Kimlik doğrulama şemasını kullanarak çerezi siler (SignOut)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Kullanıcıyı tekrar giriş sayfasına yönlendir
            return RedirectToAction("Index", "Account", new { area = "" });
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("ForgotPasswordLimiter")]
        public async Task<IActionResult> ForgotPassword(string email)
        {            
            var user = _userService.TGetByInput(email);

            if (user == null)
            {
                ViewBag.Message = "Eğer sistemimizde bu e-posta adresi kayıtlıysa, sıfırlama linki gönderilmiştir.";
                return View();
            }
            string token = Guid.NewGuid().ToString();            
            user.PasswordResetToken = token;
            user.ResetTokenExpires = DateTime.Now.AddMinutes(15);
            _userService.TUpdate(user); // Veritabanını güncelle            
            var resetLink = Url.Action("ResetPassword", "Account", new { token = token }, Request.Scheme);
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "ResetPassword.html");            
            string htmlBody = await System.IO.File.ReadAllTextAsync(templatePath);
            htmlBody = htmlBody.Replace("{{ResetLink}}", resetLink);
            await _emailService.SendEmailAsync(user.Email, "Güvenlik: Şifre Sıfırlama Talebi", htmlBody);
            ViewBag.Message = "Şifre sıfırlama linki e-posta adresinize başarıyla gönderildi.";
            return View();
        }                
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return Content("Geçersiz veya kırık bir linke tıkladınız.");
            }                       
            var user = _userService.TGetList().FirstOrDefault(x => x.PasswordResetToken == token);

            if (user == null || user.ResetTokenExpires < DateTime.Now)
            {
                return Content("Bu şifre sıfırlama linkinin süresi dolmuş (15 dakikayı geçmiş) veya geçersiz.");
            }           
            var model = new ResetPasswordDto { Token = token };
            return View(model);
        }        
        [HttpPost]
        [AllowAnonymous]
        public IActionResult ResetPassword(ResetPasswordDto model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Şifreler birbiriyle eşleşmiyor!");
                return View(model);
            }

            var user = _userService.TGetList().FirstOrDefault(x => x.PasswordResetToken == model.Token);

            if (user == null || user.ResetTokenExpires < DateTime.Now)
            {
                return Content("Güvenlik ihlali veya süresi dolmuş işlem.");
            }           
            user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);            
            user.PasswordResetToken = null;
            user.ResetTokenExpires = null;
            _userService.TUpdate(user); // Veritabanına yeni şifreyi kaydet
            return RedirectToAction("Index", "Account");
        }
    }
}
