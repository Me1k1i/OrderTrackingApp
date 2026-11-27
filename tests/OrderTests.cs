using OrderTracking.Models;
using Xunit;

namespace OrderTracking.Tests;

public class OrderTests
{
    [Fact]
    public void NewOrderStartsCreatedWithMatchingUtcTimestamps()
    {
        var order = new Order(" A-1 ", " Delivery ");

        Assert.Equal("A-1", order.OrderNumber);
        Assert.Equal("Delivery", order.Description);
        Assert.Equal(OrderStatus.Created, order.Status);
        Assert.Equal(DateTimeKind.Utc, order.CreatedAt.Kind);
        Assert.Equal(order.CreatedAt, order.UpdatedAt);
    }

    [Fact]
    public void StatusCanChangeAgainAfterCancellation()
    {
        var order = new Order("A-1", "Delivery");
        order.ChangeStatus(OrderStatus.Cancelled);
        var previous = order.UpdatedAt;

        Assert.True(order.ChangeStatus(OrderStatus.Shipped));
        Assert.Equal(OrderStatus.Shipped, order.Status);
        Assert.True(order.UpdatedAt > previous);
    }

    [Fact]
    public void RepeatingStatusPreservesModificationTime()
    {
        var order = new Order("A-1", "Delivery");
        order.ChangeStatus(OrderStatus.Delivered);
        var previous = order.UpdatedAt;

        Assert.False(order.ChangeStatus(OrderStatus.Delivered));
        Assert.Equal(previous, order.UpdatedAt);
    }
}
