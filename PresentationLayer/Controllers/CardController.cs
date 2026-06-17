using BusinessLayer.Abstract;
using BusinessLayer.ExternalServices;
using BusinessLayer.Helpers;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;
using PresentationLayer.ValidationRules;
using System.Security.Claims;
namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "User")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class CardController : Controller
    {
        private readonly ICardService _cardService;
        private readonly ISavedCardService _savedCardService;
        private readonly IyzicoPaymentService _iyzicoPaymentService;


        public CardController(ICardService cardService, ISavedCardService savedCardService, IyzicoPaymentService iyzicoPaymentService)
        {
            _cardService = cardService;
            _savedCardService = savedCardService;
            _iyzicoPaymentService = iyzicoPaymentService;
        }
        [HttpGet]
        public IActionResult LoadBalance()
        {
            var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            int userId = string.IsNullOrEmpty(userIdString) ? 1 : int.Parse(userIdString); // Test için 1 verdik

            ViewBag.UserCards=_cardService.TGetCardsByUserId(userId);
            ViewBag.CreditCards = GetMaskedCreditCards(userId);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LoadBalance(DepositViewModel model)
        {
            DepositValidator validator = new DepositValidator();
            var valResult = validator.Validate(model);
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int currentUserId = int.Parse(userIdString);
            if (!valResult.IsValid)
            {
                foreach (var error in valResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                ViewBag.UserCards = _cardService.TGetCardsByUserId(currentUserId);                
                ViewBag.CreditCards = GetMaskedCreditCards(currentUserId);

                return View(model);
            }

            // 1. Veritabanından her iki kartı da bul
            var targetKart = _cardService.TGetByID(model.IstanbulKartId); // İstanbul Kart (Hedef)
            var sourceCard = _savedCardService.TGetByID(model.CreditCardId);      // Kredi Kartı (Kaynak)

            // Güvenlik: Kartlar gerçekten bu adama mı ait?
            if (targetKart == null || sourceCard == null || sourceCard.UserId != currentUserId)
            {
                TempData["ErrorMessage"] = "Geçersiz işlem! Kart bilgileri doğrulanamadı.";
                return RedirectToAction("LoadBalance");
            }

            // 2. Iyzico'dan parayı çek (Test kartıyla işlem yapacak)
            var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "kullanici@belbim.com";
            var paymentResult = await _iyzicoPaymentService.Pay(model.Amount, sourceCard, userEmail, userIdString);

            if (paymentResult.Status == "success")
            {
                string logMesaji = $"Iyzico ile online bakiye yüklendi. (Kaynak Kart: {sourceCard.CardAlias})";
                _cardService.TAddBalanceToCard(targetKart.Id, model.Amount, logMesaji);

                TempData["SuccessMessage"] = $"İşlem Başarılı! {sourceCard.CardAlias} kartınızdan {model.Amount} TL çekilerek, {targetKart.CardName} kartınıza yüklenmiştir.";
                return RedirectToAction("LoadBalance");
            }
            else
            {
                TempData["ErrorMessage"] = $"Ödeme başarısız oldu: {paymentResult.ErrorMessage}";
                return RedirectToAction("LoadBalance");
            }
        }
        private List<SavedCard> GetMaskedCreditCards(int userId)
        {
            var creditCards = _savedCardService.TGetList().Where(x => x.UserId == userId && x.Status == true).ToList();

            foreach (var card in creditCards)
            {
                // Şifreyi çöz
                string plainNumber = DataSecurityHelper.Decrypt(card.EncryptedCardNumber);
                // Maskele ve tekrar içine at
                card.EncryptedCardNumber = DataSecurityHelper.MaskCardNumber(plainNumber);
            }

            return creditCards;
        }
    }
}
