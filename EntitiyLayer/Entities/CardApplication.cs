using Dapper.Contrib.Extensions;
using EntitiyLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Entities
{
    public class CardApplication
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public int UserId { get; set; }       
        public string GeneratedCardNumber { get; set; }
        public DateTime ApplicationDate { get; set; }
        public ApplicationStatus Status { get; set; }     
        public string? TrackingNumber { get; set; }
        public string? AdminNote { get; set; }
        public string CardName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CardType { get; set; }
        [Write(false)]
        public User User { get; set; }
    }
}
