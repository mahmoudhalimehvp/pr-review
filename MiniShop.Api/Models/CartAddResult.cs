namespace MiniShop.Api.Models;

public record CartAddResult(bool Success, string Message, decimal LineTotal);
