using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;
using System.Security.Claims;
using EntitiyLayer.Entities;
using EntitiyLayer.Enums;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "User,Admin")]
    public class UserTransferController : Controller
    {
        private readonly ICardService _cardService;
        private readonly ICardTransactionService _transactionService;

        public UserTransferController(ICardService cardService, ICardTransactionService transactionService)
        {
            _cardService = cardService;
            _transactionService = transactionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
                return RedirectToAction("Login", "Auth"); // Giriş yapmamışsa logine at

            int currentUserId = int.Parse(userIdString);

            var model = new UserTransferViewModel
            {
                // Sadece giriş yapan bu kullanıcının aktif kartlarını getiriyoruz
                MyCards = _cardService.TGetCardsByUserId(currentUserId)
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult ProcessTransfer(UserTransferViewModel model)
        {
            if (model.Amount <= 0)
            {
                TempData["ErrorMessage"] = "Transfer tutarı 0'dan büyük olmalıdır!";
                return RedirectToAction("Index");
            }
            try
            {
                // 1. Gönderen kartı bul (ve bakiyesi yetiyor mu kontrol et)
                var senderCard = _cardService.TGetCardWithUser(model.SenderCardId);
                if (senderCard == null || senderCard.Balance < model.Amount)
                {
                    TempData["ErrorMessage"] = "İşlem Reddedildi! Geçersiz kart veya yetersiz bakiye.";
                    return RedirectToAction("Index");
                }

                // 2. Alıcı kart numarasını sistemde ara (Daha önce yazdığımız metot)
                EntitiyLayer.Entities.Card receiverCard = null; // Entity'ne göre varlık tipini belirledik

                // A) Eğer "Kendi Kartlarım" seçildiyse (Dropdown'dan ID geldiyse)
                if (model.ReceiverCardId > 0)
                {
                    receiverCard = _cardService.TGetByID(model.ReceiverCardId.Value); // Direkt ID ile buluyoruz
                }
                // B) Eğer "Başka Karta" seçildiyse (Input'tan Numara geldiyse)
                else if (!string.IsNullOrEmpty(model.ReceiverCardNumber))
                {
                    receiverCard = _cardService.TGetCardByCardNumber(model.ReceiverCardNumber); // Numara ile buluyoruz
                }
                if (receiverCard == null)
                {
                    TempData["ErrorMessage"] = "Hata! Girdiğiniz kart numarasına ait aktif bir hesap bulunamadı.";
                    return RedirectToAction("Index");
                }

                // 3. Kendi kendine para göndermesini engelle (Opsiyonel ama mantıklı bir kural)
                if (senderCard.Id == receiverCard.Id)
                {
                    TempData["ErrorMessage"] = "Kendi kartınıza transfer yapamazsınız! Aynı numarayı girdiniz.";
                    return RedirectToAction("Index");
                }
                var pendingTransaction = new CardTransaction
                {
                    CardId = senderCard.Id,
                    ReceiverCardId = receiverCard.Id, // Az önce tabloya eklediğimiz kolon
                    Amount = model.Amount,
                    TransactionDate = System.DateTime.Now,
                    Status = TransferStatus.Pending, // İŞLEMİ BEKLEMEYE ALIYORUZ
                    Description = "Para Transferi - Finans Onayı Bekliyor",
                    TransactionType = TransactionType.Transfer
                    // Not: Entity tarafında zorunlu kıldığın başka bir alan varsa (örn: TransactionType) onu da buraya eklemelisin.
                };

                // Sadece veritabanına "Bekleyen İşlem" olarak kaydediyoruz, bakiyelere DOKUNMUYORUZ.
                _transactionService.TInsert(pendingTransaction);

                TempData["SuccessMessage"] = $"Talebiniz alındı! {model.ReceiverCardNumber} numaralı karta {model.Amount:N2} ₺ tutarındaki işleminiz finans onayından sonra hesaba geçecektir.";
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {
                TempData["ErrorMessage"] = "Sistemsel bir hata oluştu, işleminiz iptal edildi.";
                return RedirectToAction("Index");
            }
        }
    }
}
