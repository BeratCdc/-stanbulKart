using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using WebApi.Controllers;
using WebApi.DTOS;
using Xunit;
namespace xUnitTestProject.Tests
{
    public class CardSubscriptionManagerTests
    {
        [Fact]
        public void TDeactivateExpiredSubscriptions_ShouldOnlyDeactivate_ExpiredAndActiveSubscriptions()
        {
            var mockDal = new Mock<ICardSubscriptionDal>();
            var mockPackageService = new Mock<ISubscriptionPackageService>();
            var mockUserService = new Mock<IUserService>();
            var mockCardService = new Mock<ICardService>();

            // Senaryomuz için 3 farklı tipte abonman üretiyoruz:
            var sub1_ExpiredAndActive = new CardSubscription { Id = 1, IsActive = true, EndDate = DateTime.Now.AddDays(-2) }; // Kurban bu! Süresi 2 gün önce bitmiş.
            var sub2_ValidAndActive = new CardSubscription { Id = 2, IsActive = true, EndDate = DateTime.Now.AddDays(10) }; // Bunun süresi var, dokunulmamalı.
            var sub3_ExpiredButAlreadyPassive = new CardSubscription { Id = 3, IsActive = false, EndDate = DateTime.Now.AddDays(-5) }; // Zaten pasif, boşuna güncellenmemeli.

            var fakeList = new List<CardSubscription> { sub1_ExpiredAndActive, sub2_ValidAndActive, sub3_ExpiredButAlreadyPassive };

            // DAL (Veri erişim) katmanına "GetListAll çağrıldığında bu sahte listeyi dön" diyoruz.
            mockDal.Setup(d => d.GetAll()).Returns(fakeList);

            // Manager'ı (test edeceğimiz asıl sınıfı) ayağa kaldırıyoruz
            var manager = new CardSubscriptionManager(mockPackageService.Object, mockUserService.Object, mockDal.Object, mockCardService.Object);


            // 2. ACT (EYLEM - Gece yarısı olmuş da Hangfire metodu tetiklemiş gibi çalıştırıyoruz)
            manager.TDeactivateExpiredSubscriptions();


            // 3. ASSERT (DOĞRULAMA - Metot işini doğru yaptı mı?)

            // Kural 1: Sadece süresi biten 1 numaralı abonmanın IsActive durumu false'a çekilmiş mi?
            Assert.False(sub1_ExpiredAndActive.IsActive);

            // Kural 2: Geçerli olan 2 numaralı abonmanın durumu KESİNLİKLE true olarak kalmış mı?
            Assert.True(sub2_ValidAndActive.IsActive);

            // Kural 3: Veritabanı "Update" komutu SADECE 1 KERE (O da sub1 için) çalıştırılmış mı?
            // (Eğer metot gidip geçerli abonmanı da güncellemeye kalkarsa bu test kırmızı yanar ve bizi uyarır!)
            mockDal.Verify(d => d.Update(It.Is<CardSubscription>(s => s.Id == 1)), Times.Once);
            mockDal.Verify(d => d.Update(It.Is<CardSubscription>(s => s.Id == 2)), Times.Never);
            mockDal.Verify(d => d.Update(It.Is<CardSubscription>(s => s.Id == 3)), Times.Never);
        }
    }
}
