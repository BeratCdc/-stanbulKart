using EntitiyLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs
{
    public class CardListDto
    {
        public int Id { get; set; }
        public decimal Balance { get; set; }
        public string CardName { get; set; }
        public string CardNumber { get; set; }
        public bool IsActive { get; set; }
        public CardType Type { get; set; }
        public bool IsAutoLoadActive { get; set; }


    }
}
