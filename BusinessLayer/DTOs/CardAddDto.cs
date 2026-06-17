using EntitiyLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs
{
    public class CardAddDto
    {
        public int UserId { get; set; }
        public string CardName { get; set; }
        public string CardHolderName { get; set; }
        public string CardHolderLastName { get; set; }
        public string CardNumber { get; set; }
        public CardType Type { get; set; }
    }
}
