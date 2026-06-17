using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using EntitiyLayer.Enums;
using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;

namespace PresentationLayer.BGJobs
{
    public class CargoJobManager
    {
        private readonly ICardApplicationService _cardApplicationService; // Card yerine Application kullanıyoruz
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public CargoJobManager(
            ICardApplicationService cardApplicationService,
            INotificationService notificationService,
            IUserService userService,
            IHubContext<NotificationHub> hubContext)
        {
            _cardApplicationService = cardApplicationService;
            _notificationService = notificationService;
            _userService = userService;
            _hubContext = hubContext;
        }
        public async Task UpdateCargoStatusJob(int applicationId, ApplicationStatus newStatus)
        {
            // 1. Başvuruyu bul ve durumunu (Enum) güncelle
            var application = _cardApplicationService.TGetByID(applicationId);
            if (application == null) return;

            application.Status = newStatus;
            _cardApplicationService.TUpdate(application);

            // 2. Kullanıcıyı bul
            var user = _userService.TGetByID(application.UserId);
            if (user == null) return;

            // 3. Enum'a göre kullanıcıya gösterilecek Türkçe mesajı belirle
            string statusMessage = newStatus == ApplicationStatus.InTransit
                ? "Kartınız kargoya verilmiştir ve yoldadır. 🚚"
                : "Kartınız başarıyla teslim edilmiştir. İyi günlerde kullanın! ✅";

            // 4. Bildirim oluştur ve kaydet
            var notification = new Notification
            {
                UserId = user.Id,
                Title = newStatus == ApplicationStatus.InTransit ? "Kargoya Verildi!" : "Teslim Edildi!",
                Message = $"{application.CardName} başvurunuz için güncelleme: {statusMessage}",
                NotificationType = "info",
                ActionUrl = "/Dashboard/Index",
                IsRead = false,
                CreatedDate = DateTime.Now
            };
            _notificationService.Insert(notification);

            // 5. SignalR ile zili titret!
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", user.Email);
        }
    }
}
