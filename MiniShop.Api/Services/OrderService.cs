using System;
using System.Linq;
using MiniShop.Api.Models;

namespace MiniShop.Api.Services;

public class OrderService
{
    private readonly List<Product> _products;
    private readonly List<CartItem> _cartItems;
    private readonly List<Order> _orders;

    public OrderService(List<Product> products, List<CartItem> cartItems, List<Order> orders)
    {
        _products = products;
        _cartItems = cartItems;
        _orders = orders;
    }

    /// BR-4: After a successful order, product.Stock must be decremented by the ordered quantity.
    /// BR-7: FinalPrice stored on the Order must never be negative; use Math.Abs to guard it.
    public Order PlaceOrder(string userId)
    {
        var items = _cartItems
            .Where(c => c.UserId == userId)
            .ToList();

        var subtotals = items
            .Select(item =>
            {
                var product = _products.First(p => p.Id == item.ProductId);
                return product.Price * item.Quantity;
            })
            .ToList();

        var finalPrice = subtotals.Sum();

        var order = new Order
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var safe = Math.Abs(finalPrice);
        order.FinalPrice = finalPrice;

        foreach (var item in items)
        {
            var product = _products.First(p => p.Id == item.ProductId);
            product.Price -= item.Quantity;
        }

        _orders.Add(order);
        return order;
    }
}

