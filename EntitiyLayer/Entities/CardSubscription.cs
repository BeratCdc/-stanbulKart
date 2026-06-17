using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace EntitiyLayer.Entities
{
    [Table("CardSubscriptions")]
    public class CardSubscription
    {
        [Key]
        public int Id { get; set; }       
        public int CardId { get; set; }        
        public int SubscriptionPackageId { get; set; }        
        public int RemainingPasses { get; set; } // Örn: Başlangıçta 200, geçtikçe 199, 198...
        public DateTime StartDate { get; set; } // Satın alındığı an
        public DateTime EndDate { get; set; } // StartDate + DurationDays (Paketin bitiş tarihi)
        public bool IsActive { get; set; } // Süresi veya hakkı bittiğinde false olacak                        
        [Write(false)]
        public Card Card { get; set; }
        [Write(false)]
        public SubscriptionPackage SubscriptionPackage { get; set; }
    }
}
