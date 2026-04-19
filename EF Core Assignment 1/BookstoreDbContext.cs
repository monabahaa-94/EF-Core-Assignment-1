using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_1
{
    internal class BookstoreDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EFCoreBookstore;Trusted_Connection=True;TrustServerCertificate = true");
        }

        public DbSet<Book> Books { get; set; } 
        public DbSet<Author>Authors { get; set; }
        public DbSet<Category>Categories { get; set; }
    }
}
