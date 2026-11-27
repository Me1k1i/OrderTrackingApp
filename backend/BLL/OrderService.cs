using Microsoft.EntityFrameworkCore;
using OrderTracking.DAL;
using OrderTracking.DTOs;
using OrderTracking.Models;
using OrderTracking.Messaging;

namespace OrderTracking.BLL;

public sealed class OrderService(AppDbContext db, OrderPublisher publisher, ILogger<OrderService> logger)
{
    public async Task<IEnumerable<OrderDto>> ListAsync(CancellationToken token) =>
        (await db.Orders.AsNoTracking().OrderByDescending(o => o.Id).ToListAsync(token)).Select(OrderDto.From);

    public async Task<OrderDto> GetAsync(long id, CancellationToken token)
    {
        var order = await db.Orders.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id, token);
        return OrderDto.From(order ?? throw new KeyNotFoundException());
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken token)
    {
        var order = new Order(request.OrderNumber, request.Description);
        db.Orders.Add(order);
        await db.SaveChangesAsync(token);
        logger.LogInformation("Created order {OrderId}", order.Id);
        return OrderDto.From(order);
    }

    public async Task<OrderDto> ChangeStatusAsync(long id, OrderStatus status, CancellationToken token)
    {
        var order = await db.Orders.FindAsync([id], token) ?? throw new KeyNotFoundException();
        var previous = order.Status;
        if (order.ChangeStatus(status))
        {
            await db.SaveChangesAsync(token);
            await publisher.PublishAsync(new OrderStatusChanged(Guid.NewGuid(), id, previous, status, order.UpdatedAt));
            logger.LogInformation("Changed order {OrderId} to {Status}", id, status);
        }
        return OrderDto.From(order);
    }
}
