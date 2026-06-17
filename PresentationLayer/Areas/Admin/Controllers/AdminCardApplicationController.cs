using BusinessLayer.Abstract;
using EntitiyLayer.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;
using Hangfire;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] 
    public class AdminCardApplicationController : Controller
    {
        private readonly ICardApplicationService _cardApplicationService;
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly IUserService _userService;
        private readonly ICardService _cardService;
        private readonly IHubContext<NotificationHub> _hubContext;
        public AdminCardApplicationController(ICardApplicationService cardApplicationService, IUserService userService, IEmailService emailService, ICardService cardService, IHubContext<NotificationHub> hubContext, INotificationService notificationService)
        {
            _cardApplicationService = cardApplicationService;
            _userService = userService;
            _emailService = emailService;
            _cardService = cardService;
            _hubContext = hubContext;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {           
            var applications = _cardApplicationService.TGetAllApplicationsWithUser();
            return View(applications);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var application = _cardApplicationService.TGetByID(id);
            if (application == null || application.Status != ApplicationStatus.Pending)
            {
                return RedirectToAction("Index");
            }
            application.Status = ApplicationStatus.Approved;
            _cardApplicationService.TUpdate(application);

            var newRealCard = new EntitiyLayer.Entities.Card
            {
                UserId = application.UserId,
                CardHolderName = application.FirstName,
                CardHolderLastName = application.LastName,
                CardName = application.CardName,
                CardNumber = application.GeneratedCardNumber,
                Balance = 0,
                Type = Enum.Parse<CardType>(application.CardType, true),
                IsActive = true
            };
            _cardService.TAdd(newRealCard);
            var user = _userService.TGetByID(application.UserId);

            var successNotification = new EntitiyLayer.Entities.Notification
            {
                UserId = application.UserId,
                Title = "Kart Başvurunuz Onaylandı! 🎉",
                Message = $"{application.CardName} başvurunuz onaylanmış ve kartınız cüzdanınıza eklenmiştir.",
                NotificationType = "success",
                ActionUrl = "/Profile/Index", 
                IsRead = false,
                CreatedDate = DateTime.Now
            };
            _notificationService.Insert(successNotification);

            await _hubContext.Clients.User(user.Id.ToString()).SendAsync("ReceiveNotification", user.Email);

            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "CardApproved.html");
            string htmlBody = await System.IO.File.ReadAllTextAsync(templatePath);

            htmlBody = htmlBody.Replace("{{FirstName}}", application.FirstName)
                               .Replace("{{LastName}}", application.LastName)
                               .Replace("{{CardName}}", application.CardName)
                               .Replace("{{CardNumber}}", application.GeneratedCardNumber);

            // 4. Maili Gönder (Dosyaya Kaydet)
            await _emailService.SendEmailAsync(user.Email, "İstanbulkart Başvurunuz Onaylandı!", htmlBody);

            BackgroundJob.Schedule<PresentationLayer.BGJobs.CargoJobManager>(
            job => job.UpdateCargoStatusJob(application.Id, ApplicationStatus.InTransit),
            TimeSpan.FromMinutes(1)
            );            
            BackgroundJob.Schedule<PresentationLayer.BGJobs.CargoJobManager>(
                job => job.UpdateCargoStatusJob(application.Id, ApplicationStatus.Delivered),
                TimeSpan.FromMinutes(2)
            );
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var application = _cardApplicationService.TGetByID(id);
            if (application == null || application.Status != ApplicationStatus.Pending)
            {
                return RedirectToAction("Index");
            }            
            application.Status = ApplicationStatus.Rejected;
            application.AdminNote = "Başvurunuz kurum politikalarımıza veya girdiğiniz bilgilere istinaden onaylanmamıştır.";
            _cardApplicationService.TUpdate(application);

            var user = _userService.TGetByID(application.UserId);

            var rejectNotification = new EntitiyLayer.Entities.Notification
            {
                UserId = application.UserId,
                Title = "Kart Başvurunuz Onaylanmadı ❌",
                Message = $"{application.CardName} başvurunuz kurum politikalarımız gereği onaylanamamıştır. Detaylar e-posta adresinize iletildi.",
                NotificationType = "danger",
                ActionUrl = "/Profile/Index", 
                IsRead = false,
                CreatedDate = DateTime.Now
            };
            _notificationService.Insert(rejectNotification);


            await _hubContext.Clients.All.SendAsync("ReceiveNotification", user.Email);            
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "CardRejected.html");
            string htmlBody = await System.IO.File.ReadAllTextAsync(templatePath);

            htmlBody = htmlBody.Replace("{{FirstName}}", application.FirstName)
                               .Replace("{{LastName}}", application.LastName)
                               .Replace("{{CardName}}", application.CardName)
                               .Replace("{{AdminNote}}", application.AdminNote);            
            await _emailService.SendEmailAsync(user.Email, "İstanbulkart Başvuru Sonucu", htmlBody);

            TempData["ErrorMessage"] = "Basvuru reddedildi ve kullaniciya e-posta gonderildi.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult GetApplicationsData()
        {
            // 1. DataTables'ın arka planda gönderdiği sayfalama ve arama parametrelerini yakalıyoruz
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            // 2. Kaçar kaçar atlanacak ve kaç veri alınacak ayarlıyoruz
            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // 3. Dapper ile yazdığımız o muazzam performanslı metodumuzu çağırıyoruz
            var result = _cardApplicationService.TGetApplicationsServerSide(searchValue, skip, pageSize);

            // 4. DataTables'ın tam olarak beklediği formatta veriyi JSON olarak paketleyip yolluyoruz
            return Json(new
            {
                draw = draw,
                recordsTotal = result.TotalCount,
                recordsFiltered = result.FilteredCount,
                data = result.Data
            });
        }
    }
}