using System.Diagnostics;
using OrderTracking.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using OrderTracking.BLL;
using OrderTracking.Messaging;

namespace OrderTracking.Controllers;

[ApiController]
[Route("api/orders/{id:long}/events")]
public sealed class OrderEventsController(OrderService orders, OrderSubscriptions subscriptions) : ControllerBase
{
    [HttpGet]
    [Produces("text/event-stream")]
    public async Task Get(long id, CancellationToken token)
    {
        await orders.GetAsync(id, token);
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache, no-transform";
        HttpContext.Features.Get<IHttpResponseBodyFeature>()?.DisableBuffering();

        var connectionContext = Activity.Current?.Context;
        await foreach (var notification in subscriptions.Listen(id, token))
        {
            var change = notification?.Change;
            using var send = notification is null ? null : OrderTracing.Source.StartActivity(
                "sse.send", ActivityKind.Internal, notification.Context,
                links: connectionContext is { } connection ? [new ActivityLink(connection)] : null);
            if (change is not null)
            {
                OrderTracing.TagEvent(send, change);
            }

            var eventType = change is OrderDeleted ? "event: OrderDeleted\n" : "";
            var frame = change is null ? ": keep-alive\n\n"
                : $"{eventType}id: {change.EventId}\ndata: {JsonSerializer.Serialize(change, change.GetType(), OrderEvent.Json)}\n\n";
            try
            {
                await Response.WriteAsync(frame, token);
                await Response.Body.FlushAsync(token);
            }
            catch (Exception exception) when (!token.IsCancellationRequested)
            {
                OrderTracing.RecordError(send, exception);
                throw;
            }
            if (change is OrderDeleted)
            {
                break;
            }
        }
    }
}
