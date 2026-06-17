using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService;

        public NotificationController(INotificationService notificationService, IUserService userService)
        {
            _notificationService = notificationService;
            _userService = userService;
        }
        [HttpGet]
        public IActionResult ReadAndRedirect(int id)
        {
            var notification = _notificationService.GetById(id);

            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                _notificationService.Update(notification);
            }

            // Gidecek bir adres varsa oraya yönlendir
            if (notification != null && !string.IsNullOrEmpty(notification.ActionUrl))
            {
                return Redirect(notification.ActionUrl);
            }

            // Yoksa varsayılan olarak profil sayfasına veya anasayfaya yönlendir
            return RedirectToAction("Index", "Profile");
        }
        [HttpPost]
        public IActionResult DeleteNotification(int id)
        {
            var notification = _notificationService.GetById(id);
            if (notification != null)
            {
                // HARD DELETE YERİNE SOFT DELETE YAPIYORUZ
                notification.IsDeleted = true;

                _notificationService.Update(notification); // Sadece güncelliyoruz

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Bildirim bulunamadı." });
        }
        [HttpGet]
        public IActionResult AllNotifications()
        {
            // 1. Kullanıcıyı bul
            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Index", "Login");

            var user = _userService.TGetUserByEmail(userEmail);
            if (user == null) return RedirectToAction("Index", "Login");

            // 2. Dapper üzerinden yazılan metot ile TÜM bildirimleri getir
            var allNotifications = _notificationService.TGetAllNotificationsByUserId(user.Id);

            return View(allNotifications);
        }
        [HttpPost]
        public IActionResult MarkAllAsRead()
        {
            // 1. Giriş yapan kullanıcıyı bul
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail)) return Json(new { success = false });

            var user = _userService.TGetUserByEmail(userEmail);
            if (user == null) return Json(new { success = false });

            // 2. Kullanıcının okunmamış tüm bildirimlerini getir
            var unreadNotifications = _notificationService.TGetUnreadNotificationsByUserId(user.Id);

            // 3. Hepsini okundu olarak işaretle
            foreach (var item in unreadNotifications)
            {
                item.IsRead = true;
                _notificationService.Update(item);
            }

            return Json(new { success = true });
        }
        [HttpGet]
        public IActionResult ReloadNotifications()
        {
            // Bu kod arka planda UserNotificationsViewComponent'i tekrar çalıştırır
            // ve yepyeni güncel HTML'i bir parça olarak geri döndürür.
            return ViewComponent("UserNotifications");
        }
    }
}
