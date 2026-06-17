using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "User")]
    public class SimulatorController : Controller
    {
        private readonly string _apiUrl = "https://localhost:7136/api";
        private readonly ICardService _cardService;

        public SimulatorController(ICardService cardService)
        {
            _cardService = cardService;
        }
        [HttpGet]
        public IActionResult Turnstile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);           
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Index", "Login"); // Login sayfanın adı/yolu neyse ona göre düzelt
            }
            int currentUserId = int.Parse(userIdString);       
            var userCards = _cardService.TGetCardsByUserId(currentUserId);
            ViewBag.UserCards = userCards;            
            ViewBag.CardCount = userCards != null ? userCards.Count : 0;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Pass(string cardNumber)
        {
            using (var client = new HttpClient())
            {                
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };                
                var loginData = new { Email = "turnike@belbim.com", Password = "123456" };
                var loginContent = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");
                var loginResponse = await client.PostAsync($"{_apiUrl}/Auth/login", loginContent);
                if (!loginResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] = "API'ye bağlanılamadı veya Token alınamadı!";
                    return RedirectToAction("Turnstile");
                }
                var loginResultString = await loginResponse.Content.ReadAsStringAsync();                
                var loginResult = JsonSerializer.Deserialize<LoginResponseDto>(loginResultString, options);                
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResult.Token);
                var passData = new { CardNumber = cardNumber };
                var passContent = new StringContent(JsonSerializer.Serialize(passData), Encoding.UTF8, "application/json");
                var passResponse = await client.PostAsync($"{_apiUrl}/Turnike/gecis", passContent);
                var passResultString = await passResponse.Content.ReadAsStringAsync();
                var passResult = JsonSerializer.Deserialize<TurnikeResponseDto>(passResultString, options);
                if (passResponse.IsSuccessStatusCode)
                {
                    TempData["Success"] = $"{passResult.Message} Kalan Bakiyeniz: {passResult.KalanBakiye} TL";
                }
                else
                {
                    TempData["Error"] = passResult.Message ?? "Geçiş reddedildi.";
                }

                return RedirectToAction("Turnstile");
            }

        }
        [HttpPost]
        public IActionResult GenerateTicket(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber))
            {
                TempData["Error"] = "Lütfen QR üretmek için bir kart seçin!";
                return RedirectToAction("Turnstile");
            }

            // QR Üretme İşlemleri
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(cardNumber, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeImage = qrCode.GetGraphic(20);

            string base64Image = Convert.ToBase64String(qrCodeImage);
            ViewBag.QrCodeImage = $"data:image/png;base64,{base64Image}";
            ViewBag.GeneratedCardNumber = cardNumber;

            // HATA BURADAN DA KAYNAKLANABİLİR: Sayfa yenilenince kart listesi kaybolmasın diye tekrar gerçek ID ile dolduruyoruz!
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int currentUserId = int.Parse(userIdString); // Artık 1'e fallback yapmıyoruz

            ViewBag.UserCards = _cardService.TGetCardsByUserId(currentUserId);
            ViewBag.CardCount = ViewBag.UserCards != null ? ViewBag.UserCards.Count : 0;

            return View("Turnstile");
        }
    }

    // Gelen JSON verilerini karşılayacak şık ve güvenli mini nesnelerimiz (DTO)
    public class LoginResponseDto
    {
        public string Token { get; set; }
    }

    public class TurnikeResponseDto
    {
        public string Message { get; set; }
        public decimal KalanBakiye { get; set; }
    }
}

