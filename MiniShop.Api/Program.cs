using MiniShop.Api.Models;
using MiniShop.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<List<Product>>();
builder.Services.AddSingleton<List<CartItem>>();
builder.Services.AddSingleton<List<Order>>();
builder.Services.AddSingleton<List<User>>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<CartService>();
builder.Services.AddSingleton<OrderService>();

builder.Services.AddControllers();

var app = builder.Build();

var products = app.Services.GetRequiredService<List<Product>>();

products.AddRange(
    new[]
    {
        new Product { Id = 1, Name = "Basic Widget", Price = 5.99m, Stock = 10 },
        new Product { Id = 2, Name = "Advanced Widget", Price = 12.49m, Stock = 20 },
        new Product { Id = 3, Name = "Premium Widget", Price = 25.00m, Stock = 5 },
        new Product { Id = 4, Name = "Starter Gadget", Price = 7.50m, Stock = 30 },
        new Product { Id = 5, Name = "Pro Gadget", Price = 49.99m, Stock = 8 },
        new Product { Id = 6, Name = "Elite Gadget", Price = 99.99m, Stock = 3 },
        new Product { Id = 7, Name = "Entry Phone", Price = 199.99m, Stock = 15 },
        new Product { Id = 8, Name = "Midrange Phone", Price = 399.99m, Stock = 25 },
        new Product { Id = 9, Name = "Flagship Phone", Price = 999.99m, Stock = 4 },
        new Product { Id = 10, Name = "Small TV", Price = 299.99m, Stock = 7 },
        new Product { Id = 11, Name = "Medium TV", Price = 599.99m, Stock = 6 },
        new Product { Id = 12, Name = "Large TV", Price = 1199.99m, Stock = 2 },
        new Product { Id = 13, Name = "Noise-Cancelling Headphones", Price = 149.99m, Stock = 40 },
        new Product { Id = 14, Name = "Gaming Console", Price = 499.99m, Stock = 12 },
        new Product { Id = 15, Name = "Wireless Mouse", Price = 24.99m, Stock = 100 }
    });

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
