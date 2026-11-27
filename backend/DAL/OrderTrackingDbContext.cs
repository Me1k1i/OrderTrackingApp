using Microsoft.EntityFrameworkCore;

namespace OrderTracking.DAL;

public sealed class OrderTrackingDbContext(DbContextOptions<OrderTrackingDbContext> options)
    : DbContext(options);
