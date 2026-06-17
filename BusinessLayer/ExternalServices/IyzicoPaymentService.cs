using BusinessLayer.Helpers;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BusinessLayer.ExternalServices
{
    public class IyzicoPaymentService
    {
        private readonly Iyzipay.Options _options;

        public IyzicoPaymentService(IConfiguration configuration)
        {
            _options = new Iyzipay.Options
            {
                ApiKey = configuration["IyzicoSettings:ApiKey"],
                SecretKey = configuration["IyzicoSettings:SecretKey"],
                BaseUrl = configuration["IyzicoSettings:BaseUrl"]
            };
        }

        public async Task<Payment> Pay(decimal price, EntitiyLayer.Entities.SavedCard card, string userEmail, string userId)
        {
            Console.WriteLine("--- IYZICO ÖNCESİ VERİ KONTROLÜ ---");
            Console.WriteLine($"CardHolderName: {card.CardHolderName}");
            Console.WriteLine($"ExpireMonth: {card.ExpireMonth}");
            Console.WriteLine($"ExpireYear: {card.ExpireYear}");

            string decryptedNumber = DataSecurityHelper.Decrypt(card.EncryptedCardNumber);
            string cleanCardNumber = decryptedNumber.Replace(" ", "").Replace("-", "").Trim();
            Console.WriteLine($"Çözülen Kart Numarası: {cleanCardNumber}");
            Console.WriteLine("-----------------------------------");
            CreatePaymentRequest request = new CreatePaymentRequest();
            request.Price = price.ToString();
            request.PaidPrice = price.ToString(); 
            request.Currency = Currency.TRY.ToString();
            request.Installment = 1; // Tek çekim


            PaymentCard paymentCard = new PaymentCard();
            paymentCard.CardHolderName = card.CardHolderName;

            paymentCard.CardNumber = cleanCardNumber;
           
            paymentCard.ExpireMonth = card.ExpireMonth;
            paymentCard.ExpireYear = card.ExpireYear;
            paymentCard.Cvc = "123";
            request.PaymentCard = paymentCard;

            Buyer buyer = new Buyer();
            buyer.Id = userId;
            buyer.Name = "Test";
            buyer.Surname = "User";
            buyer.Email = userEmail;
            buyer.IdentityNumber = "11111111111"; 
            buyer.RegistrationAddress = "Istanbul";
            buyer.City = "Istanbul";
            buyer.Country = "Turkey";
            request.Buyer = buyer;

            Address billingAddress = new Address();
            billingAddress.ContactName = "Test User";
            billingAddress.City = "Istanbul";
            billingAddress.Country = "Turkey";
            billingAddress.Description = "Kadikoy / Istanbul";
            billingAddress.ZipCode = "34742";
            request.BillingAddress = billingAddress;

            // 2. Teslimat Adresi (ShippingAddress) - Bakiye de olsa zorunludur
            Address shippingAddress = new Address();
            shippingAddress.ContactName = "Test User";
            shippingAddress.City = "Istanbul";
            shippingAddress.Country = "Turkey";
            shippingAddress.Description = "Kadikoy / Istanbul";
            shippingAddress.ZipCode = "34742";
            request.ShippingAddress = shippingAddress;

            List<BasketItem> basketItems = new List<BasketItem>();
            BasketItem firstBasketItem = new BasketItem();

            firstBasketItem.Id = "BY-001"; // Sistemin için benzersiz bir ürün kodu (Bakiye Yükleme)
            firstBasketItem.Name = "Istanbul Kart Bakiye Yükleme";
            firstBasketItem.Category1 = "Dijital Cüzdan"; // Kategori adı
            firstBasketItem.ItemType = BasketItemType.VIRTUAL.ToString(); // ÇOK ÖNEMLİ: Kargo gerektirmeyen sanal bir ürün olduğunu belirtiyoruz
            firstBasketItem.Price = price.ToString(new System.Globalization.CultureInfo("en-US")); // Ürünün fiyatı (Çekilen tutarla aynı)

            basketItems.Add(firstBasketItem);
            request.BasketItems = basketItems;
            return await Task.Run(() => Iyzipay.Model.Payment.Create(request, _options));
        }
    }
}
