using Microsoft.EntityFrameworkCore;
using Bookstore_IceTask.Models;

namespace Bookstore_IceTask.Data
{
    internal class BookstoreContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost\SQLEXPRESS;Database=BookstoreDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var b = modelBuilder.Entity<Book>();
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).IsRequired();
            b.Property(x => x.Author).IsRequired();
            b.Property(x => x.Price).IsRequired();
            b.Property(x => x.Stock).IsRequired();
        }
    }
}
