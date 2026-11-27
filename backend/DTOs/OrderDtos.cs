using System.ComponentModel.DataAnnotations;
using OrderTracking.Models;

namespace OrderTracking.DTOs;

public sealed class CreateOrderRequest(string? orderNumber, string? description)
{
    [Required(ErrorMessage = "Введите номер заказа.")]
    [MaxLength(80, ErrorMessage = "Не более 80 символов.")]
    [RegularExpression(@"[A-Za-zА-Яа-яЁё0-9_-]+", ErrorMessage = "Используйте русские или латинские буквы, цифры, дефис или подчёркивание.")]
    public string OrderNumber { get; } = orderNumber?.Trim() ?? "";

    [Required(ErrorMessage = "Введите описание.")]
    [MaxLength(2000, ErrorMessage = "Не более 2000 символов.")]
    public string Description { get; } = description?.Trim() ?? "";
}

public record ChangeStatusRequest([Required, EnumDataType(typeof(OrderStatus))] OrderStatus? Status);
public record OrderDto(long Id, string OrderNumber, string Description, OrderStatus Status, DateTime CreatedAt, DateTime UpdatedAt)
{
    public static OrderDto From(Order order) =>
        new(order.Id, order.OrderNumber, order.Description, order.Status, order.CreatedAt, order.UpdatedAt);
}
