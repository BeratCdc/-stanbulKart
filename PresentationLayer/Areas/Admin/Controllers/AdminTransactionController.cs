using BusinessLayer.Abstract;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class AdminTransactionController : Controller
    {
        private readonly ICardService _cardService;

        public AdminTransactionController(ICardService cardService)
        {
            _cardService = cardService;
        }

        public IActionResult Index()
        {
            var values = _cardService.TGetAllTransactionsForAdmin();
            return View(values);
        }
        public IActionResult ExportToExcel()
        {
            // 1. Veritabanından güncel kullanıcı listesini çekiyoruz
            var cards = _cardService.TGetAllTransactionsForAdmin();

            // 2. Yeni bir Excel Çalışma Kitabı (Workbook) oluşturuyoruz
            using (var workbook = new XLWorkbook())
            {
                // 3. Bir sayfa ekliyoruz ve adını veriyoruz
                var worksheet = workbook.Worksheets.Add("Geçmiş Harcamalar Listesi");

                // 4. Başlık satırlarını (Header) oluşturuyoruz
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Ad Soyad";
                worksheet.Cell(1, 3).Value = "Kart Numarası";
                worksheet.Cell(1, 4).Value = "Harcama Miktarı";
                worksheet.Cell(1, 5).Value = "Tarih";
                worksheet.Cell(1, 6).Value = "Açıklama";

                // Başlıkları biraz süsleyelim (Burası opsiyonel ama kurumsal görünür)
                var headerRange = worksheet.Range("A1:F1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;

                // 5. Verileri satır satır döngüyle Excel'e yazıyoruz
                int rowCount = 2; // Veriler 2. satırdan başlayacak
                foreach (var card in cards)
                {
                    worksheet.Cell(rowCount, 1).Value = card.TransactionId;
                    worksheet.Cell(rowCount, 2).Value = card.FullName;
                    worksheet.Cell(rowCount, 3).Value = card.CardNumber;
                    worksheet.Cell(rowCount, 4).Value = card.Amount;
                    worksheet.Cell(rowCount, 5).Value = card.TransactionDate;
                    worksheet.Cell(rowCount, 6).Value = card.Description;
                    rowCount++;
                }

                // Sütun genişliklerini içeriğe göre otomatik ayarla
                worksheet.Columns().AdjustToContents();

                // 6. Dosyayı bir MemoryStream (Hafıza Akışı) içine kaydediyoruz
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    // 7. Tarayıcıya "Sana bir Excel dosyası gönderiyorum, bunu indir" diyoruz
                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "YuklemeGecmisi" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
                    );
                }
            }
        }
    }
}
