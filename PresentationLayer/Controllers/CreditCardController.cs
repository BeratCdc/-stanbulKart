using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using BusinessLayer.ExternalServices;

namespace PresentationLayer.Controllers
{
    public class CreditCardController : Controller
    {
        private readonly ISavedCardService _savedCardService;
        private readonly CurrencyService _currencyService;
        private readonly IyzicoPaymentService _ıyzicoPaymentService;
        public CreditCardController(ISavedCardService savedCardService, CurrencyService currencyService, IyzicoPaymentService iyzicoService)
        {
            _savedCardService = savedCardService;
            _currencyService = currencyService;
            _ıyzicoPaymentService = iyzicoService;
        }

        public async Task<IActionResult> Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Index", "Login");
            int currentUserId = int.Parse(userIdString);
            ViewBag.UsdRate = await _currencyService.GetUsdRateAsync();
            var userCards = _savedCardService.TGetList().Where(x => x.UserId == currentUserId).ToList();            
            foreach (var card in userCards)
            {
                string plainNumber = DataSecurityHelper.Decrypt(card.EncryptedCardNumber);
                card.EncryptedCardNumber = DataSecurityHelper.MaskCardNumber(plainNumber);
            }
            return View(userCards);
        }
        [HttpGet]
        public IActionResult AddCard()
        {
            return View();
        }
        [HttpPost]
        [EnableRateLimiting("AddCardLimiter")]
        public IActionResult AddCard(SavedCardAddDto model)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Index", "Account");
            }
            int currentUserId = int.Parse(userIdString);
            string encryptedCardNumber = DataSecurityHelper.Encrypt(model.CardNumber);
            var savedCard = new EntitiyLayer.Entities.SavedCard
            {
                UserId = currentUserId,
                CardAlias = model.CardAlias,
                CardHolderName = model.CardHolderName,
                ExpireMonth = model.ExpireMonth,
                ExpireYear = model.ExpireYear,
                EncryptedCardNumber = encryptedCardNumber
            };
            _savedCardService.TAdd(savedCard);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult DeleteCard(int id)
        {
            var card = _savedCardService.TGetByID(id);
            if (card == null)
            {
                return NotFound();
            }
            _savedCardService.TDelete(card);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DepositMoney(int cardId, decimal amount)
        {
            var card = _savedCardService.TGetByID(cardId);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card == null)
            {
                TempData["Error"] = "Kredi kartı bağlantısı kurulamadı. Lütfen geçerli bir kart seçin.";
                return RedirectToAction("LoadBalance"); // Hata verip sayfaya geri yolla
            }

            // Iyzico'ya git ve ödeme isteği at
            var paymentResult = await _ıyzicoPaymentService.Pay(amount, card, userEmail, userId);

            if (paymentResult.Status == "success")
            {
                // DB GÜNCELLEME: Kullanıcının bakiyesini artır
                // _userService.AddBalance(userId, amount);

                TempData["Message"] = "Ödeme Başarılı! Bakiyeniz güncellendi.";
                return RedirectToAction("Index");
            }
            else
            {
                // Hata mesajını Iyzico'dan alıp kullanıcıya gösteriyoruz
                ViewBag.Error = paymentResult.ErrorMessage;
                return View("PaymentError");
            }
        }
    }
}
