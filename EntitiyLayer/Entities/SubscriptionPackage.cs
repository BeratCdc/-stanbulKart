using Dapper.Contrib.Extensions;
using EntitiyLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Entities
{
    [Table("SubscriptionPackages")]
    public class SubscriptionPackage
    {
        [Key]
        public int Id { get; set; }
        public string PackageName { get; set; } // Örn: "Öğrenci Aylık Abonman"
        public string Description { get; set; } // Örn: "30 gün boyunca 200 biniş hakkı sağlar."
        public decimal Price { get; set; } // Örn: 250.00 (Cashback bakiyesinden düşecek tutar)
        public int TotalPassLimit { get; set; } // Örn: 200 (Paketin vereceği toplam hak)
        public int DurationDays { get; set; } // Örn: 30 (Paketin geçerlilik süresi)
        public bool IsActive { get; set; } // Bu paket şu an satışta mı?
        public CardType? AllowedCardType { get; set; }
    }
}
