using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.ViewComponents
{
    public class UserNotificationsViewComponent : ViewComponent
    {
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService; 

        public UserNotificationsViewComponent(INotificationService notificationService, IUserService userService)
        {
            _notificationService = notificationService;
            _userService = userService;
        }

        public IViewComponentResult Invoke()
        {
            var userEmail = ((System.Security.Claims.ClaimsIdentity)User.Identity).FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail)) return View(new List<Notification>());

            var user = _userService.TGetUserByEmail(userEmail);
            if (user == null) return View(new List<Notification>());

            // 1. Tüm okunmamış bildirimleri çek
            var allUnreadNotifications = _notificationService.TGetUnreadNotificationsByUserId(user.Id);

            // 2. TOPLAM SAYIYI ViewBag içine at (Zildeki rozet için)
            ViewBag.UnreadCount = allUnreadNotifications.Count;

            // 3. Ekranda çok yer kaplamasın diye sadece en yeni 5 tanesini seç
            var top5Notifications = allUnreadNotifications.OrderByDescending(x => x.CreatedDate).Take(5).ToList();

            // Modele sadece bu 5 tanesini gönderiyoruz
            return View(top5Notifications);
        }
    }
}