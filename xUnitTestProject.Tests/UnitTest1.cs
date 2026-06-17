using Moq;
using Xunit;
using WebApi.Controllers;
using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using WebApi.DTOS;
using Microsoft.AspNetCore.Mvc;
using System;
namespace xUnitTestProject.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void PassTurnstile_WithActiveSubscription_ShouldDeductPassAndNotBalance()
        {
            // 1. ARRANGE (HAZIRLIK - Dublörleri Sahneye Alýyoruz)
            var mockCardService = new Mock<ICardService>();
            var mockSubService = new Mock<ICardSubscriptionService>();
            var mockTransactionService = new Mock<ICardTransactionService>();
            // Ýçinde 50 TL olan sahte bir kart 
            var fakeCard = new Card { Id = 1, CardNumber = "123456", Balance = 50.0m, IsActive = true };

            // Ýçinde 5 biniþ kalmýþ sahte bir abonman
            var fakeSub = new CardSubscription { Id = 1, RemainingPasses = 5, EndDate = DateTime.Now.AddDays(10), IsActive = true };

            mockCardService.Setup(s => s.TGetCardByCardNumber("123456")).Returns(fakeCard);
            mockSubService.Setup(s => s.TGetActiveSubscriptionByCardId(1)).Returns(fakeSub);

            var controller = new TurnikeController(mockCardService.Object, mockSubService.Object, mockTransactionService.Object);
            var request = new TurnikePassRequest { CardNumber = "123456" };

            // 2. ACT (EYLEM - Geçiþ Yap butonuna basýlýyor)
            var result = controller.PassTurnstile(request);

            // 3. ASSERT (DOÐRULAMA - Sonuçlar Beklediðimiz Gibi Mi?)
            Assert.Equal(4, fakeSub.RemainingPasses); // Biniþ hakký 5'ten 4'e düþtü mü?
            Assert.Equal(50.0m, fakeCard.Balance); // Ana para 50 TL olarak kaldý mý?
            mockSubService.Verify(s => s.TUpdate(fakeSub), Times.Once); // Veritabaný güncelleme komutu çalýþtý mý?
            Assert.IsType<OkObjectResult>(result); // Ýþlem baþarýlý (200 OK) döndü mü?
        }
        [Fact]
        public void PassTurnstile_WithoutSubscriptionAndInsufficientBalance_ShouldReturnBadRequest()
        {
            // 1. ARRANGE (HAZIRLIK - Fakir Kart Senaryosu)
            var mockCardService = new Mock<ICardService>();
            var mockSubService = new Mock<ICardSubscriptionService>();
            var mockTransactionService = new Mock<ICardTransactionService>();
            // Test için sahte kart üretiyoruz: Ýçinde sadece 5 TL var!
            var fakeCard = new EntitiyLayer.Entities.Card { Id = 2, CardNumber = "987654", Balance = 5.0m, IsActive = true };

            // Bu kartýn hiçbir aktif abonmaný YOK (Sistem veritabanýnda bulamayýp null dönecek)
            EntitiyLayer.Entities.CardSubscription nullSubscription = null;

            // Dublörlere senaryoyu veriyoruz
            mockCardService.Setup(s => s.TGetCardByCardNumber("987654")).Returns(fakeCard);
            mockSubService.Setup(s => s.TGetActiveSubscriptionByCardId(2)).Returns(nullSubscription);

            // Controller'ý ayaða kaldýrýp geçiþ isteðini hazýrlýyoruz
            var controller = new TurnikeController(mockCardService.Object, mockSubService.Object, mockTransactionService.Object);
            var request = new TurnikePassRequest { CardNumber = "987654" };

            // 2. ACT (EYLEM - Bakiyesi yetersiz kartý turnikeye okutma aný)
            var result = controller.PassTurnstile(request);

            // 3. ASSERT (DOÐRULAMA - Sistem güvenlik kurallarýný iþletti mi?)

            // KURAL 1: Ýþlem baþarýsýz olmalý ve API bize HTTP 400 (Bad Request) dönmeli!
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            // KURAL 2: Adamýn 5 TL'si haksýz yere çekilmemeli, bakiye 5 TL olarak kalmalý!
            Assert.Equal(5.0m, fakeCard.Balance);

            // KURAL 3 (ÇOK ÖNEMLÝ): "Karttan para düþme" (TDeductBalanceFromCard) metodu ASLA ÇALIÞMAMALI!
            // Times.Never parametresi ile Moq kütüphanesine "Bu metodun tetiklenmediðinden emin ol" diyoruz.
            mockCardService.Verify(s => s.TDeductBalanceFromCard(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

    }
}