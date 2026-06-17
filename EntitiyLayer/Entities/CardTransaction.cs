using EntitiyLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Entities
{
    public class CardTransaction
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public int CardId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public TransferStatus Status { get; set; } = TransferStatus.Pending;
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Description { get; set; }
        public int? ReceiverCardId { get; set; }

    }
}

