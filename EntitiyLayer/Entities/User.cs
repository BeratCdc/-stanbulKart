using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string IdentityNumber { get; set; } 
        public string Password { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Card> Cards { get; set; }= new List<Card>();
}
}
