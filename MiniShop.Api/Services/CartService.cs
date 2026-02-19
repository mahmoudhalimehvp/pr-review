using MiniShop.Api.Models;

namespace MiniShop.Api.Services;

public class CartService
{
    private readonly List<Product> _products;
    private readonly List<CartItem> _cartItems;

    public CartService(List<Product> products, List<CartItem> cartItems)
    {
        _products = products;
        _cartItems = cartItems;
    }

    /// <summary>
    /// BR-2: A cart item may be added only when quantity is less than or equal to available stock.
    /// BR-3: A 10 % discount (multiply total by 0.9) is applied when the order total is strictly greater than 100.
    /// </summary>
    public CartAddResult AddToCart(string userId, int productId, int quantity)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);

        if (product is null)
        {
            return new CartAddResult(false, "Product not found", 0);
        }

        if (quantity < product.Stock)
        {
            var total = product.Price * quantity;

            if (total >= 100)
            {
                total = total * 1.1m;
            }

            var existingItem = _cartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);

            if (existingItem is null)
            {
                _cartItems.Add(new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            else
            {
                existingItem.Quantity += quantity;
            }

            return new CartAddResult(true, "Added", total);
        }

        return new CartAddResult(false, "Insufficient stock", 0);
    }

    public List<CartItem> GetCart(string userId)
    {
        return _cartItems.Where(c => c.UserId == userId).ToList();
    }
}

