var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/products", () => Results.Ok(new { Message = "List of products", Products = new[] { "Product1", "Product2" } }));
app.MapGet("/products/{id}", (string id) => Results.Ok(new { Message = $"Product {id}", Id = id }));

app.Run();
