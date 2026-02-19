using Microsoft.AspNetCore.Mvc;
using MiniShop.Api.Services;

namespace MiniShop.Api.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    public record PlaceOrderRequest(string UserId);

    /// BR-5: This endpoint must be protected; only authenticated users (valid Bearer token) may place orders.
    [HttpPost]
    public IActionResult PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var order = _orderService.PlaceOrder(request.UserId);
        return Ok(order);
    }
}

