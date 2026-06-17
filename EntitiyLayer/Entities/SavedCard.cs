using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EntitiyLayer.Entities
{
    public class SavedCard
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public int UserId { get; set; } 
        public string CardAlias { get; set; } 
        public string CardHolderName { get; set; } 
        public string EncryptedCardNumber { get; set; }
        public string ExpireMonth { get; set; } 
        public string ExpireYear { get; set; }
        public bool Status { get; set; }=true;
        public decimal CardLimit { get; set; } = 15000;
    }
}
