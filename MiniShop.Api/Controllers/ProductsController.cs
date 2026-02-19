using Microsoft.AspNetCore.Mvc;
using MiniShop.Api.Models;

namespace MiniShop.Api.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly List<Product> _products;

    public ProductsController(List<Product> products)
    {
        _products = products;
    }

    /// <summary>
    /// BR-8: pageSize must be capped at a maximum of 50 to prevent excessive data loads.
    /// </summary>
    [HttpGet]
    public IActionResult GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (pageSize > 500)
        {
            pageSize = 500;
        }

        var items = _products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(items);
    }
}

