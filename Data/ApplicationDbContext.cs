using Microsoft.EntityFrameworkCore;
using OpenTelemetryDemo.Models;

namespace OpenTelemetryDemo.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
        });

        // Seed some initial data
        modelBuilder
            .Entity<Product>()
            .HasData(
                new Product
                {
                    Id = 1,
                    Name = "Sample Product 1",
                    Description = "This is a sample product for demonstration",
                    Price = 29.99m,
                    CreatedAt = new DateTime(2024, 8, 30, 0, 0, 0, DateTimeKind.Utc),
                },
                new Product
                {
                    Id = 2,
                    Name = "Sample Product 2",
                    Description = "Another sample product for testing",
                    Price = 49.99m,
                    CreatedAt = new DateTime(2024, 9, 4, 0, 0, 0, DateTimeKind.Utc),
                }
            );
    }
}
