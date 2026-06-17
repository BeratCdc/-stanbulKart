using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using Iyzipay.Model.V2.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class CardSubscriptionManager : ICardSubscriptionService
    {
        private readonly ICardSubscriptionDal _cardSubscriptionDal;
        private readonly IUserService _userService;
        private readonly ISubscriptionPackageService _packageService;
        private readonly ICardService _cardService;

        public CardSubscriptionManager(ISubscriptionPackageService packageService, IUserService userService, ICardSubscriptionDal cardSubscriptionDal, ICardService cardService)
        {
            _packageService = packageService;
            _userService = userService;
            _cardSubscriptionDal = cardSubscriptionDal;
            _cardService = cardService;
        }

        public void TAdd(CardSubscription t)
        {
            _cardSubscriptionDal.Insert(t);
        }


        public void TDelete(CardSubscription t)
        {
            _cardSubscriptionDal.Delete(t);
        }

        public CardSubscription TGetActiveSubscriptionByCardId(int cardId)
        {
            return _cardSubscriptionDal.GetActiveSubscription(cardId);
        }

        public (bool IsSuccess, string Message) TBuySubscription(int userId, int cardId, int packageId)
        {
            var user = _userService.TGetByID(userId);
            var package = _packageService.TGetByID(packageId);
            var targetCard = _cardService.TGetByID(cardId); // Kural 2 için kartı çekiyoruz

            // 0. Temel Güvenlik
            if (user == null || package == null || targetCard == null || !package.IsActive)
                return (false, "Geçersiz işlem veya paket bulunamadı.");

            // 1. KURAL: Üzerinde Aktif Abonman Var Mı?
            var activeSubscription = _cardSubscriptionDal.GetActiveSubscription(cardId);
            if (activeSubscription != null)
            {
                return (false, "Bu kartın zaten süresi devam eden aktif bir abonmanı bulunmaktadır! Yeni paket alınamaz.");
            }
            if (package.AllowedCardType.HasValue && targetCard.Type != package.AllowedCardType.Value)
            {                
                return (false, "İşlem başarısız: Seçtiğiniz paket bu kart türü ile satın alınamaz! (Örn: Sadece Öğrenci kartları içindir)");
            }
            int studentType = 2; // Öğrenci kartının Enum numarası (Veritabanında 2 ise böyle kalsın)

            if (package.AllowedCardType.HasValue)
            {
                // Durum A: Bu özel bir paket (Örn: Öğrenci Paketi). Kart tipi uymuyorsa REDDET!
                if (targetCard.Type != package.AllowedCardType.Value)
                {
                    return (false, "İşlem başarısız: Seçtiğiniz paket bu kart türü ile satın alınamaz!");
                }
            }
            else
            {
                // Durum B: Bu genel bir paket (Örn: Tam Paket). Eğer kart ÖĞRENCİ ise REDDET!
                if ((int)targetCard.Type == studentType)
                {
                    return (false, "Öğrenci kartları Tam Abonman alamaz, lütfen Öğrenci Abonmanı paketini seçiniz!");
                }
            }
            if (user.CashbackBalance < package.Price)
                return (false, "Kumbara bakiyeniz bu paketi satın almak için yetersiz!");
            user.CashbackBalance -= package.Price;
            _userService.TUpdate(user);
            var newSubscription = new CardSubscription
            {
                CardId = cardId,
                SubscriptionPackageId = packageId,
                RemainingPasses = package.TotalPassLimit,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(package.DurationDays),
                IsActive = true
            };

            _cardSubscriptionDal.Insert(newSubscription);

            return (true, "Abonman başarıyla satın alındı ve kartınıza yüklendi!");
        }
        public CardSubscription TGetByID(int id)
        {
            return _cardSubscriptionDal.GetById(id);
        }

        public List<CardSubscription> TGetList()
        {
            return _cardSubscriptionDal.GetAll();
        }

        public void TUpdate(CardSubscription t)
        {
            _cardSubscriptionDal.Update(t);
        }

        public List<SubscriptionDetailDto> TGetSubscriptionsByUserId(int userId)
        {
            return _cardSubscriptionDal.GetSubscriptionsByUserId(userId);
        }
        public void TDeactivateExpiredSubscriptions()
        {
            // 1. Veritabanındaki TÜM abonmanları getir (Dapper veya EF kullanıyorsan kendi metodunu çağır)
            var allSubscriptions = _cardSubscriptionDal.GetAll();

            // 2. Sadece "Hâlâ Aktif OLAN" ve "Bitiş Tarihi Bugünden KÜÇÜK olanları" (Süresi bitenleri) filtrele
            var expiredSubs = allSubscriptions.Where(x => x.IsActive == true && x.EndDate < DateTime.Now).ToList();

            // 3. Bulunan bu çöp abonmanları tek tek dön ve fişini çek!
            foreach (var sub in expiredSubs)
            {
                sub.IsActive = false; // Artık resmen pasif!
                _cardSubscriptionDal.Update(sub); // Veritabanını güncelle
            }
        }

        public (List<SubscriptionDetailDto> Data, int TotalCount, int FilteredCount) TGetUserSubscriptionsServerSide(int userId, string searchValue, int skip, int take)
        {
            // Doğrudan DAL'a paslıyoruz
            return _cardSubscriptionDal.GetUserSubscriptionsServerSide(userId, searchValue, skip, take);
        }
    }
}
