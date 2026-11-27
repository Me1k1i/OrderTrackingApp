namespace OrderTracking.Models;

public enum OrderStatus { Created, Shipped, Delivered, Cancelled }

public sealed class Order
{
    public long Id { get; private set; }
    public string OrderNumber { get; private set; }
    public string Description { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public Order(string orderNumber, string description)
    {
        OrderNumber = orderNumber.Trim();
        Description = description.Trim();
        Status = OrderStatus.Created;
        CreatedAt = UpdatedAt = UtcNow();
    }

    internal static Order FromHistory(string orderNumber, string description, OrderStatus status,
        DateTime createdAt, DateTime updatedAt)
    {
        return new Order(orderNumber, description)
        {
            Status = status,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };
    }

    private static DateTime UtcNow()
    {
        var ticks = DateTime.UtcNow.Ticks;
        return new DateTime(ticks - ticks % 10, DateTimeKind.Utc);
    }

    public bool ChangeStatus(OrderStatus status)
    {
        if (Status == status)
        {
            return false;
        }

        Status = status;
        UpdatedAt = new DateTime(Math.Max(UtcNow().Ticks, UpdatedAt.Ticks + 10), DateTimeKind.Utc);
        return true;
    }
}
