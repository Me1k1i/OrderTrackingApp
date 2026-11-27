using Microsoft.AspNetCore.Mvc;
using OrderTracking.BLL;
using OrderTracking.DTOs;

namespace OrderTracking.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(OrderService orders) : ControllerBase
{
    [HttpGet]
    public Task<IEnumerable<OrderDto>> List(CancellationToken token) => orders.ListAsync(token);

    [HttpGet("{id:long}")]
    public Task<OrderDto> Get(long id, CancellationToken token) => orders.GetAsync(id, token);

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request, CancellationToken token)
    {
        var order = await orders.CreateAsync(request, token);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken token)
    {
        await orders.DeleteAsync(id, token);
        return NoContent();
    }

    [HttpPatch("{id:long}/status")]
    public Task<OrderDto> ChangeStatus(long id, ChangeStatusRequest request, CancellationToken token) =>
        orders.ChangeStatusAsync(id, request.Status!.Value, token);
}
