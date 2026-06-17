using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalCards { get; set; }
        public decimal TotalSystemVolume { get; set; } 
        public int TotalTransactions { get; set; }
    }
}
