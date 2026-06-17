using EntitiyLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.DTOs
{
    public class TransactionHistoryDto
    {
        public int TransactionId { get; set; }
        public string FullName { get; set; }
        public string CardNumber { get; set; }
        public decimal Amount { get; set; }
        public string TransactionDate { get; set; }
        public string Description { get; set; }
        public TransactionType TransactionType { get; set; }
    }
}
