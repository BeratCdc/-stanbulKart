using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using EntitiyLayer.Entities;
using EntitiyLayer.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "User")]
    public class CardApplicationController : Controller
    {
        private readonly ICardApplicationService _cardApplicationService;
        public CardApplicationController(ICardApplicationService cardApplicationService)
        {
            _cardApplicationService = cardApplicationService;
        }
        private string GenerateRandomCardNumber()
        {
            Random random = new Random();
            string cardNumber = "";
            for (int i = 0; i < 4; i++) // 4x4 = 16 hane
            {
                cardNumber += random.Next(1000, 10000).ToString();
            }
            return cardNumber;
        }
        [HttpGet]
        public IActionResult Apply()
        {           
            var dto = new CardApplicationAddDto
            {
                GeneratedCardNumber = GenerateRandomCardNumber()
            };
            return View(dto);
        }
        [HttpPost]
        public IActionResult Apply(CardApplicationAddDto dto)
        {
            // 1. Giriş yapmış kullanıcının ID'sini Claims'ten alıyoruz
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");

            int currentUserId = int.Parse(userIdString);

            // 2. Yeni başvuru nesnesini oluşturuyoruz (AutoMapper da kullanabilirdin, manuel de olur)
            var application = new CardApplication
            {
                UserId = currentUserId,
                GeneratedCardNumber = dto.GeneratedCardNumber,
                ApplicationDate = DateTime.Now,
                Status = ApplicationStatus.Pending // İlk durum: Onay Bekliyor!
            };

            // 3. Veritabanına kaydediyoruz
            _cardApplicationService.TAdd(application);

            // 4. Başarılı olunca "Başvurularım" (MyApplications) sayfasına yönlendir (Bunu bir sonraki adımda yapacağız)
            TempData["SuccessMessage"] = "Kart başvurunuz başarıyla alındı ve yönetici onayına sunuldu!";
            return RedirectToAction("MyApplications");
        }
        [HttpGet]
        public IActionResult MyApplications()
        {
            // Kullanıcının kendi başvurularını listelediği sayfa
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int currentUserId = int.Parse(userIdString);

            var applications = _cardApplicationService.TGetApplicationsByUserId(currentUserId);
            return View(applications);
        }
    }
}
