var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/orders", () => Results.Ok(new { Message = "List of orders", Orders = new[] { "Order1", "Order2" } }));
app.MapGet("/orders/{id}", (string id) => Results.Ok(new { Message = $"Order {id}", Id = id }));

app.Run();
