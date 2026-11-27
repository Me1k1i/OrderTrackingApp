using System.Text.Json;
using System.Text.Json.Serialization;
using OrderTracking.Models;

namespace OrderTracking.Messaging;

public record OrderStatusChanged(Guid EventId, long OrderId, OrderStatus PreviousStatus, OrderStatus NewStatus, DateTime ChangedAt)
{
    public const string Queue = "order-status-changed";
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },

    };
}
