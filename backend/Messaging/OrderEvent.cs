using System.Text.Json;
using System.Text.Json.Serialization;
using OrderTracking.Models;

namespace OrderTracking.Messaging;

public abstract record OrderEvent(
    [property: JsonRequired] Guid EventId,
    [property: JsonRequired] long OrderId,
    [property: JsonRequired] DateTime ChangedAt)
{
    public const string Queue = "order-status-changed";
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };
}

public sealed record OrderStatusChanged(Guid EventId, long OrderId,
    [property: JsonRequired] OrderStatus PreviousStatus,
    [property: JsonRequired] OrderStatus NewStatus, DateTime ChangedAt)
    : OrderEvent(EventId, OrderId, ChangedAt);

public sealed record OrderDeleted(Guid EventId, long OrderId, DateTime ChangedAt)
    : OrderEvent(EventId, OrderId, ChangedAt);
