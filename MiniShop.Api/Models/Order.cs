namespace MiniShop.Api.Models;

public class Order
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
    public decimal FinalPrice { get; set; }
    public DateTime PlacedAt { get; set; }
}
