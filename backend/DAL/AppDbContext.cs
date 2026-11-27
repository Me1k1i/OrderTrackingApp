using Microsoft.EntityFrameworkCore;
using OrderTracking.Models;

namespace OrderTracking.DAL;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var order = modelBuilder.Entity<Order>();
        order.HasIndex(x => x.OrderNumber).IsUnique();
        order.Property(x => x.OrderNumber).HasMaxLength(80);
        order.Property(x => x.Description).HasMaxLength(2000);
        order.Property(x => x.Status).HasConversion<string>();
        order.Property(x => x.UpdatedAt).IsConcurrencyToken();
    }
}
