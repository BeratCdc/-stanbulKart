using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs
{
    public class ExchangeRateDto
    {
        public string Currency { get; set; } 
        public decimal BuyRate { get; set; }
        public decimal SellRate { get; set; }
    }
}
