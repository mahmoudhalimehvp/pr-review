using MiniShop.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<List<Product>>();
builder.Services.AddSingleton<List<CartItem>>();
builder.Services.AddSingleton<List<Order>>();
builder.Services.AddSingleton<List<User>>();

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
