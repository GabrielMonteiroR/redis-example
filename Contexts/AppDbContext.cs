using System;
using Microsoft.EntityFrameworkCore;
using RedisProject.Entities;

namespace RedisProject.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
    }
}
public static class DbContextExtensions
{
    public static void Seed(this AppDbContext context)
    {
        if (!context.Products.Any())
        {
            context.Products.AddRange(
                new Product { Id = 1, Name = "Laptop", sku = "LPT-001", Price = 1200.00m },
                new Product { Id = 2, Name = "Mouse", sku = "MSE-002", Price = 25.50m },
                new Product { Id = 3, Name = "Keyboard", sku = "KBD-003", Price = 75.00m },
                new Product { Id = 4, Name = "Monitor", sku = "MON-004", Price = 300.00m },
                new Product { Id = 5, Name = "Headphones", sku = "HDP-005", Price = 150.00m },
                new Product { Id = 6, Name = "Webcam", sku = "WBC-006", Price = 80.00m },
                new Product { Id = 7, Name = "USB Hub", sku = "HUB-007", Price = 45.00m },
                new Product { Id = 8, Name = "External SSD", sku = "SSD-008", Price = 120.00m },
                new Product { Id = 9, Name = "Desk Lamp", sku = "LMP-009", Price = 35.00m },
                new Product { Id = 10, Name = "Gaming Chair", sku = "CHR-010", Price = 250.00m },
                new Product { Id = 11, Name = "Microphone", sku = "MIC-011", Price = 110.00m },
                new Product { Id = 12, Name = "Docking Station", sku = "DCK-012", Price = 180.00m },
                new Product { Id = 13, Name = "Mouse Pad", sku = "PAD-013", Price = 15.00m },
                new Product { Id = 14, Name = "HDMI Cable", sku = "CBL-014", Price = 12.00m }

            );
            context.SaveChanges();
        }
    }
}
