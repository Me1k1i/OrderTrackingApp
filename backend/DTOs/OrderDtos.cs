using System.ComponentModel.DataAnnotations;
using OrderTracking.Models;

namespace OrderTracking.DTOs;

public record CreateOrderRequest([property: Required, MaxLength(80)] string OrderNumber,
    [property: Required, MaxLength(2000)] string Description);
public record ChangeStatusRequest([property: Required, EnumDataType(typeof(OrderStatus))] OrderStatus? Status);
public record OrderDto(long Id, string OrderNumber, string Description, OrderStatus Status, DateTime CreatedAt, DateTime UpdatedAt)
{
    public static OrderDto From(Order order) =>
        new(order.Id, order.OrderNumber, order.Description, order.Status, order.CreatedAt, order.UpdatedAt);
}
