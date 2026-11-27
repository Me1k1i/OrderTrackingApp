using Microsoft.EntityFrameworkCore;
using OrderTracking.DAL;
using OrderTracking.DTOs;
using OrderTracking.Models;
using OrderTracking.Messaging;

namespace OrderTracking.BLL;

public sealed class OrderService(AppDbContext dbContext, OrderPublisher publisher, ILogger<OrderService> logger)
{
    public async Task<IEnumerable<OrderDto>> ListAsync(CancellationToken token)
    {
        var orders = await dbContext.Orders.AsNoTracking()
            .OrderByDescending(order => order.Id)
            .ToListAsync(token);
        return orders.Select(OrderDto.From);
    }

    public async Task<OrderDto> GetAsync(long id, CancellationToken token)
    {
        var order = await dbContext.Orders.AsNoTracking().SingleOrDefaultAsync(order => order.Id == id, token);
        return OrderDto.From(order ?? throw new KeyNotFoundException());
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken token)
    {
        var order = new Order(request.OrderNumber, request.Description);
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(token);
        logger.LogInformation("Created order {OrderId}", order.Id);
        return OrderDto.From(order);
    }

    public async Task DeleteAsync(long id, CancellationToken token)
    {
        var deletedCount = await dbContext.Orders.Where(order => order.Id == id).ExecuteDeleteAsync(token);
        if (deletedCount == 0)
        {
            throw new KeyNotFoundException();
        }

        await publisher.PublishAsync(new OrderDeleted(Guid.NewGuid(), id, DateTime.UtcNow));
        logger.LogInformation("Deleted order {OrderId}", id);
    }

    public async Task<OrderDto> ChangeStatusAsync(long id, OrderStatus status, CancellationToken token)
    {
        var order = await dbContext.Orders.FindAsync([id], token) ?? throw new KeyNotFoundException();
        var previousStatus = order.Status;
        if (order.ChangeStatus(status))
        {
            await dbContext.SaveChangesAsync(token);
            await publisher.PublishAsync(new OrderStatusChanged(Guid.NewGuid(), id, previousStatus, status, order.UpdatedAt));
            logger.LogInformation("Changed order {OrderId} to {Status}", id, status);
        }
        return OrderDto.From(order);
    }
}
