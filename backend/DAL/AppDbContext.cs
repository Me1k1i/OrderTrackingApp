using Microsoft.EntityFrameworkCore;
using OrderTracking.Models;

namespace OrderTracking.DAL;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Order>();
        entity.HasIndex(order => order.OrderNumber).IsUnique();
        entity.Property(order => order.OrderNumber).HasMaxLength(80);
        entity.Property(order => order.Description).HasMaxLength(2000);
        entity.Property(order => order.Status).HasConversion<string>();
        entity.Property(order => order.UpdatedAt).IsConcurrencyToken();
    }
}
