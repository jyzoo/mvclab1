using Microsoft.EntityFrameworkCore;
using MvcLab1.Models;

namespace MvcLab1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Таблицы БД
        public DbSet<Product> Products { get; set; }

        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================= PRODUCTS =================

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                entity.HasIndex(p => p.Category)
                    .HasDatabaseName("IX_Products_Category");
            });

            // ================= CARS =================

            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Brand)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.Model)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.Price)
                    .HasColumnType("decimal(18,2)");

                entity.Property(c => c.EngineVolume)
                    .HasColumnType("decimal(3,1)");
            });
        }
    }
}