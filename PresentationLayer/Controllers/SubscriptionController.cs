using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    public class SubscriptionController : Controller
    {
        private readonly ISubscriptionPackageService _packageService;
        private readonly ICardService _cardService;
        private readonly IUserService _userService;
        private readonly ICardSubscriptionService _cardSubscriptionService;

        public SubscriptionController(
            ISubscriptionPackageService packageService,
            ICardService cardService,
            IUserService userService,
            ICardSubscriptionService cardSubscriptionService)
        {
            _packageService = packageService;
            _cardService = cardService;
            _userService = userService;
            _cardSubscriptionService = cardSubscriptionService;
        }
        public IActionResult Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Index", "Login");

            int currentUserId = Convert.ToInt32(userIdString);

            var user = _userService.TGetByID(currentUserId);
            ViewBag.CashbackBalance = user?.CashbackBalance ?? 0;
            
            var userCards = _cardService.TGetCardsByUserId(currentUserId);
            ViewBag.UserCards = userCards;
            
            var activePackages = _packageService.TGetActivePackages();
            ViewBag.MySubscriptions = _cardSubscriptionService.TGetSubscriptionsByUserId(currentUserId);
            return View(activePackages);
        }        
        [HttpPost]
        public IActionResult BuyPackage(int cardId, int packageId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Index", "Login");
            }

            int currentUserId = Convert.ToInt32(userIdString);

            var result = _cardSubscriptionService.TBuySubscription(currentUserId, cardId, packageId);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }            
            return RedirectToAction("Index");
        }
        [HttpPost]        
        public IActionResult GetSubscriptionsData()
        {
            // 1. DataTables'ın gönderdiği sayfalama ve arama verilerini yakalıyoruz
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // 2. GİRİŞ YAPAN KULLANICININ ID'SİNİ YAKALIYORUZ (Kritik Güvenlik Adımı)
            // Not: ASP.NET Core Identity veya JWT kullanıyorsan genelde ID bu şekilde alınır.
            // Eğer Session veya başka bir yöntem kullanıyorsan burayı kendi sistemine göre değiştirebilirsin.
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = Convert.ToInt32(userIdString);

            // 3. Sadece bu kullanıcıya ait abonmanları getiriyoruz!
            var result = _cardSubscriptionService.TGetUserSubscriptionsServerSide(userId, searchValue, skip, pageSize);

            // 4. Tablonun beklediği JSON formatında geri fırlatıyoruz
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
