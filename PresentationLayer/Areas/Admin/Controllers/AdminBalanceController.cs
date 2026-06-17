using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Areas.Admin.Models;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminBalanceController : Controller
    {
        private readonly ICardService _cardService;
        private readonly IUserService _userService;

        public AdminBalanceController(ICardService cardService, IUserService userService)
        {
            _cardService = cardService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new AdminBalanceViewModel
            {
                AllCards = _cardService.TGetAllCardsWithUsers(),
                AllUsers = _userService.TGetActiveUsers()
            };
            return View(model);
        }
        [HttpGet]
        public IActionResult GetCardsByUser(int userId)
        {         
            var cards = _cardService.TGetCardsByUserId(userId);
            
            var result = cards.Select(c => new
            {
                id = c.Id,
                cardNumber = c.CardNumber,
                balance = c.Balance
            }).ToList();

            
            return Json(result);
        }
        [HttpPost]
        public IActionResult ProcessBalance(AdminBalanceViewModel model)
        {
            var card = _cardService.TGetCardWithUser(model.SelectedCardId);
            if (card == null)
            {
                TempData["ErrorMessage"] = "Kart bulunamadı!";
                return RedirectToAction("Index", new { area = "Admin" });
            }
            if (model.Amount <= 0)
            {
                TempData["ErrorMessage"] = "Tutar 0'dan büyük olmalıdır!";
                return RedirectToAction("Index", new { area = "Admin" });
            }

            try
            {
                if (model.OperationType == "Add")
                {
                    _cardService.TAddBalanceToCard(model.SelectedCardId, model.Amount, "Sistem Yöneticisi (Admin) tarafından bakiye yüklendi.");
                    TempData["SuccessMessage"] = "Bakiye başarıyla yüklendi!";
                }
                else if (model.OperationType == "Deduct")
                {
                    if (card.Balance < model.Amount)
                    {
                        // İşlemi durdur ve admini uyar!
                        TempData["ErrorMessage"] = $"İşlem Reddedildi! Kartın mevcut bakiyesi ({card.Balance:N2} ₺), kesmek istediğiniz tutardan ({model.Amount:N2} ₺) daha az.";
                        return RedirectToAction("Index", new { area = "Admin" });
                    }
                    // İsteğe bağlı: Burada kartın bakiyesi, düşülecek tutardan az mı diye kontrol edebilirsin
                    _cardService.TDeductBalanceFromCard(model.SelectedCardId, model.Amount);
                    TempData["SuccessMessage"] = "Bakiye başarıyla düşüldü!";
                }

                return RedirectToAction("Index", new { area = "Admin" });
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "İşlem sırasında kritik bir hata oluştu!";
                return RedirectToAction("Index", new { area = "Admin" });
            }
        }
    }
}
