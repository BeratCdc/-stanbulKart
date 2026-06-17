using BusinessLayer.Abstract;
using EntitiyLayer.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "TransferApprover")]
    public class TransferApprovalController : Controller
    {
        private readonly ICardTransactionService _transactionService;
        private readonly ICardService _cardService;

        // Dependency Injection
        public TransferApprovalController(ICardTransactionService transactionService, ICardService cardService)
        {
            _transactionService = transactionService;
            _cardService = cardService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            // Veritabanından sadece "Pending" (Onay Bekleyen) işlemleri çekiyoruz
            var pendingTransfers = _transactionService.TGetList().Where(x => x.Status == TransferStatus.Pending).ToList();
            return View(pendingTransfers);
        }

        // 2. İŞLEMİ ONAYLA VE PARAYI TRANSFER ET
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var transaction = _transactionService.TGetByID(id);

            // Güvenlik: İşlem var mı ve gerçekten beklemede mi? (Biri URL'den hacklemeye çalışmasın)
            if (transaction == null || transaction.Status != TransferStatus.Pending)
            {
                TempData["ErrorMessage"] = "Geçersiz veya daha önce işlem görmüş bir kayıt!";
                return RedirectToAction("Index");
            }

            var senderCard = _cardService.TGetByID(transaction.CardId);
            var receiverCard = _cardService.TGetByID(transaction.ReceiverCardId.Value);

            // Son Bakiye Kontrolü (İşlem beklerken adam parasını başka yerde harcamış olabilir!)
            if (senderCard.Balance >= transaction.Amount)
            {
                // A) Bakiyeleri Güncelle
                senderCard.Balance -= transaction.Amount;
                receiverCard.Balance += transaction.Amount;

                // B) İşlem Durumunu "Onaylandı" Yap
                transaction.Status = TransferStatus.Approved;
                transaction.Description = "Para Transferi - Onaylandı";
                // C) Veritabanına Kaydet
                _cardService.TUpdate(senderCard);
                _cardService.TUpdate(receiverCard);
                _transactionService.TUpdate(transaction);

                // İPUCU: Buraya daha sonra SignalR bildirim kodunu ve e-posta gönderimini ekleyebilirsin!

                TempData["SuccessMessage"] = "Transfer başarıyla onaylandı ve tutar hesaba geçti.";
            }
            else
            {
                // Para yetersizse direkt reddet
                transaction.Status = TransferStatus.Rejected;
                _transactionService.TUpdate(transaction);
                TempData["ErrorMessage"] = "Göndericinin bakiyesi yetersiz olduğu için işlem otomatik reddedildi.";
            }

            return RedirectToAction("Index");
        }

        // 3. İŞLEMİ REDDET
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var transaction = _transactionService.TGetByID(id);

            if (transaction != null && transaction.Status == TransferStatus.Pending)
            {
                transaction.Status = TransferStatus.Rejected;
                transaction.Description = "Para Transferi - Reddedildi";
                _transactionService.TUpdate(transaction);

                TempData["SuccessMessage"] = "Transfer işlemi reddedildi.";
                // İPUCU: Kullanıcıya "Transferiniz finans ekibimiz tarafından reddedildi" bildirimi atabilirsin.
            }

            return RedirectToAction("Index");
        }
    }
}
