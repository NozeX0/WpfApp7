using Microsoft.EntityFrameworkCore;
using EfCategoriesWpfApp.Models;

namespace EfCategoriesWpfApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EfCategoriesWpfDb;Trusted_Connection=True;");
        }
    }
}