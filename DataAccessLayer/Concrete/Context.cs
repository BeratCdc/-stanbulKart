using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntitiyLayer.Entities;

namespace DataAccessLayer.Concrete
{
    public class Context : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Role> Roles { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // "Data Source" kısmına verdiğin isim, proje klasöründe oluşacak .db dosyasının adıdır.
            optionsBuilder.UseSqlite("Data Source=Istanbulkart.db");
        }
    }
}
