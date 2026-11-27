using System.ComponentModel.DataAnnotations;
using OrderTracking.Models;

namespace OrderTracking.DTOs;

public record CreateOrderRequest([Required, MaxLength(80)] string OrderNumber,
    [Required, MaxLength(2000)] string Description);
public record ChangeStatusRequest([Required, EnumDataType(typeof(OrderStatus))] OrderStatus? Status);
public record OrderDto(long Id, string OrderNumber, string Description, OrderStatus Status, DateTime CreatedAt, DateTime UpdatedAt)
{
    public static OrderDto From(Order order) =>
        new(order.Id, order.OrderNumber, order.Description, order.Status, order.CreatedAt, order.UpdatedAt);
}
