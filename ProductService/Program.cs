// ═══════════════════════════════════════════════════════════
// ProductService/Program.cs
// پورت: 5002
// ═══════════════════════════════════════════════════════════

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// داده‌های نمونه (در واقعیت از Database می‌آید)
var products = new[]
{
    new { Id = 1, Name = "Laptop Pro",     Price = 1200.00m, Stock = 15  },
    new { Id = 2, Name = "Wireless Mouse", Price =   29.99m, Stock = 100 },
    new { Id = 3, Name = "USB-C Hub",      Price =   45.00m, Stock = 50  }
};

// GET /products → همه محصولات
app.MapGet("/products", () => Results.Ok(products));

// GET /products/2 → یک محصول با ID
// {id:int} → فقط عدد صحیح قبول می‌کند
app.MapGet("/products/{id:int}", (int id) =>
{
    var p = products.FirstOrDefault(x => x.Id == id);
    return p is not null
        ? Results.Ok(p)
        : Results.NotFound(new { Message = $"Product {id} not found" });
});

app.MapGet("/health", () =>
    Results.Ok(new { Status = "Healthy", Service = "ProductService" }));

app.Run();