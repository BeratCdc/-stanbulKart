using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs
{
    public class SavedCardAddDto
    {
        public string CardAlias { get; set; } 
        public string CardHolderName { get; set; } 
        public string CardNumber { get; set; } 
        public string ExpireMonth { get; set; }
        public string ExpireYear { get; set; }
        public string CVV { get; set; }
    }
}
