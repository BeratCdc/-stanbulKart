using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace EntitiyLayer.Entities
{
    [Dapper.Contrib.Extensions.Table("Users")]
    public class User
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string IdentityNumber { get; set; } 
        public string Password { get; set; }
        public decimal CashbackBalance { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; } = true;
        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpires { get; set; }
        public bool IsDeleted { get; set; } = false;
        [Write(false)]
        public ICollection<Card> Cards { get; set; }= new List<Card>();
        [Write(false)]
        public Role Role { get; set; }
    }
}
