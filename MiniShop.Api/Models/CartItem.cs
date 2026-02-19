namespace MiniShop.Api.Models;

public class CartItem
{
    public string UserId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
