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

        await foreach (var change in subscriptions.Listen(id, token))
        {
            var eventType = change is OrderDeleted ? "event: OrderDeleted\n" : "";
            var frame = change is null ? ": keep-alive\n\n"
                : $"{eventType}id: {change.EventId}\ndata: {JsonSerializer.Serialize(change, change.GetType(), OrderEvent.Json)}\n\n";
            await Response.WriteAsync(frame, token);
            await Response.Body.FlushAsync(token);
            if (change is OrderDeleted)
            {
                break;
            }
        }
    }
}
