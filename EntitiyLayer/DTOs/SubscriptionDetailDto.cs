using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.DTOs
{
    public class SubscriptionDetailDto
    {
        public int Id { get; set; }
        public string CardNumber { get; set; } // Cards tablosundan gelecek
        public string PackageName { get; set; } // SubscriptionPackages tablosundan gelecek
        public int RemainingPasses { get; set; }
        public int TotalPasses { get; set; } // Yüzde hesabı için paketin orijinal limiti
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}
