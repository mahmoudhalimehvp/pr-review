using Microsoft.AspNetCore.Mvc;
using MiniShop.Api.Models;
using MiniShop.Api.Services;

namespace MiniShop.Api.Controllers;

public record AddToCartRequest(string UserId, int ProductId, int Quantity);

[ApiController]
[Route("cart")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// BR-2: Only adds item when quantity ≤ stock. BR-3: Applies 10 % discount for totals > 100.
    /// </summary>
    [HttpPost("add")]
    public IActionResult Add([FromBody] AddToCartRequest request)
    {
        var result = _cartService.AddToCart(request.UserId, request.ProductId, request.Quantity);

        if (result.Success)
        {
            return Ok(result);
        }

        return BadRequest(result.Message);
    }

    [HttpGet("{userId}")]
    public IActionResult Get(string userId)
    {
        var items = _cartService.GetCart(userId);
        return Ok(items);
    }
}

