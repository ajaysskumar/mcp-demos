using Microsoft.EntityFrameworkCore;
using OrderAPI.Models;

namespace OrderAPI.Data;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed a couple of sample orders for demo purposes
        modelBuilder.Entity<Order>().HasData(
            new Order { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), CustomerName = "Alice", PhoneNumber = "555-0101", OrderDate = DateTime.UtcNow.AddDays(-3), TotalAmount = 49.99m },
            new Order { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), CustomerName = "Bob", PhoneNumber = "555-0202", OrderDate = DateTime.UtcNow.AddDays(-1), TotalAmount = 125.50m }
        );
    }
}
