using System.Diagnostics;
using OrderTracking.Diagnostics;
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
        Activity.Current?.SetTag("order.id", id);
        var order = await dbContext.Orders.AsNoTracking().SingleOrDefaultAsync(order => order.Id == id, token);
        return OrderDto.From(order ?? throw new KeyNotFoundException());
    }

    public Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken token) =>
        OrderTracing.RunAsync("order.create", null, OrderStatus.Created, async activity =>
    {
        var order = new Order(request.OrderNumber, request.Description);
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(token);
        activity?.SetTag("order.id", order.Id);
        logger.LogInformation("Created order {OrderId}", order.Id);
        return OrderDto.From(order);
    });

    public Task DeleteAsync(long id, CancellationToken token) =>
        OrderTracing.RunAsync("order.delete", id, null, async activity =>
    {
        var deletedCount = await dbContext.Orders.Where(order => order.Id == id).ExecuteDeleteAsync(token);
        if (deletedCount == 0)
        {
            throw new KeyNotFoundException();
        }

        var change = new OrderDeleted(Guid.NewGuid(), id, DateTime.UtcNow);
        OrderTracing.TagEvent(activity, change);
        await publisher.PublishAsync(change);
        logger.LogInformation("Deleted order {OrderId}", id);
        return deletedCount;
    });

    public Task<OrderDto> ChangeStatusAsync(long id, OrderStatus status, CancellationToken token) =>
        OrderTracing.RunAsync("order.change_status", id, status, async activity =>
    {
        var order = await dbContext.Orders.FindAsync([id], token) ?? throw new KeyNotFoundException();
        var previousStatus = order.Status;
        if (order.ChangeStatus(status))
        {
            await dbContext.SaveChangesAsync(token);
            var change = new OrderStatusChanged(Guid.NewGuid(), id, previousStatus, status, order.UpdatedAt);
            OrderTracing.TagEvent(activity, change);
            await publisher.PublishAsync(change);
            logger.LogInformation("Changed order {OrderId} to {Status}", id, status);
        }
        return OrderDto.From(order);
    });
}
