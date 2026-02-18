using ECommerce.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Data
{
    public class ProductsStoreContext:IdentityDbContext<ApplicationUser>
    {
        public ProductsStoreContext(DbContextOptions<ProductsStoreContext> options):base(options)

        {
            

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Categories> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categories>()
                .HasKey(c => c.CategoryId);

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasOne(p=>p.Categories)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

        }
    }
}
