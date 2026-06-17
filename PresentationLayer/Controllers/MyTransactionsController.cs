using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "User")]
    public class MyTransactionsController : Controller
    {
        private readonly ICardService _card;
        private readonly ICardTransactionService _cardTransactionService;

        public MyTransactionsController(ICardService card, ICardTransactionService cardTransactionService)
        {
            _card = card;
            _cardTransactionService = cardTransactionService;
        }
        [HttpGet]
        public IActionResult MyTransactions()
        {
            return View();
        }
        [HttpPost]
        public IActionResult GetTransactionsData()
        {
            // 1. Giriş yapan kullanıcının ID'sini alıyoruz
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Json(new { error = "Kullanıcı bulunamadı" });

            int userId = int.Parse(userIdString);

            // 2. DataTables'ın arka planda gönderdiği parametreleri yakalıyoruz
            var draw = Request.Form["draw"].FirstOrDefault(); // Çizim sırası (DataTables için zorunlu)
            var start = Request.Form["start"].FirstOrDefault(); // Kaçıncı kayıttan başlayacak (Skip)
            var length = Request.Form["length"].FirstOrDefault(); // Kaç kayıt getirecek (Take/PageSize)
            var searchValue = Request.Form["search[value]"].FirstOrDefault(); // Arama kutusuna yazılan kelime

            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // 3. Yazdığımız o harika servisi çağırıyoruz
            var result = _cardTransactionService.TGetTransactionsServerSide(userId, searchValue, skip, pageSize);

            // 4. DataTables'ın DİLİNDEN anladığı o standart JSON formatını dönüyoruz (İsimler birebir aynı olmalı)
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
