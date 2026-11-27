using System.Text.Json;
using System.Text.Json.Serialization;
using OrderTracking.Models;

namespace OrderTracking.Messaging;

public record OrderStatusChanged(
    [property: JsonRequired] Guid EventId,
    [property: JsonRequired] long OrderId,
    [property: JsonRequired] OrderStatus PreviousStatus,
    [property: JsonRequired] OrderStatus NewStatus,
    [property: JsonRequired] DateTime ChangedAt)
{
    public const string Queue = "order-status-changed";
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };
}
