using Dapper.Contrib.Extensions;
using EntitiyLayer.Enums;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Entities
{
    [Dapper.Contrib.Extensions.Table("Cards")]
    public class Card
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public string CardName { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string CardHolderLastName { get; set; }
        public CardType Type { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int UserId { get; set; }
        public bool IsAutoLoadActive { get; set; }
        public decimal Balance { get; set; } = 0;
        [Write(false)]
        public User User { get; set; }  
    }
}
