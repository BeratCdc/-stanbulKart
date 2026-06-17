using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;
using System.Security.Claims;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
                return RedirectToAction("Login", "Auth", new { area = "Admin" });
            int currentUserId = int.Parse(userIdString);
            var user = _userService.TGetByID(currentUserId);
            var model = new UserProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult UpdateProfile(UserProfileViewModel model)
        {
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var user = _userService.TGetByID(currentUserId);
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                _userService.TUpdateUserProfile(user);
                TempData["ProfileSuccess"] = "Kişisel bilgileriniz başarıyla güncellendi!";
            }
            catch (System.Exception)
            {
                TempData["ProfileError"] = "Bilgiler güncellenirken bir hata oluştu.";
            }
            return RedirectToAction("Index", new { area = "Admin" });
        }
        [HttpPost]
        public IActionResult ChangePassword(UserProfileViewModel model)
        {
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = _userService.TGetByID(currentUserId);
            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.Password);
            if (!isPasswordCorrect)
            {
                TempData["PasswordError"] = "Mevcut şifrenizi yanlış girdiniz!";
                return RedirectToAction("Index", new { area = "Admin" });
            }
            if (model.NewPassword != model.ConfirmNewPassword)
            {
                TempData["PasswordError"] = "Yeni şifreler birbiriyle uyuşmuyor!";
                return RedirectToAction("Index", new { area = "Admin" });
            }
            try
            {
                string hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
                _userService.TChangeUserPassword(currentUserId, hashedNewPassword);
                TempData["PasswordSuccess"] = "Şifreniz başarıyla ve güvenle değiştirildi!";
            }
            catch (System.Exception)
            {
                TempData["PasswordError"] = "Şifre güncellenirken sistemsel bir hata oluştu.";
            }
            return RedirectToAction("Index", new { area = "Admin" });
        }
    }
}


