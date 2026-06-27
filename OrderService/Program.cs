// ═══════════════════════════════════════════════════════════
// OrderService/Program.cs
// ساده‌ترین Microservice ممکن
// پورت: 5001 | هیچ dependency خارجی ندارد
// ═══════════════════════════════════════════════════════════

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// ── لیست سفارشات ─────────────────────────────────────────
// این endpoint وقتی Gateway /api/orders را دریافت می‌کند
// درخواست را به اینجا (http://localhost:5001/orders) فوروارد می‌کند
app.MapGet("/orders", () =>
    Results.Ok(new[]
    {
        new { Id = 1, Product = "Laptop",   Amount = 2500.00m, Status = "Delivered" },
        new { Id = 2, Product = "Mouse",    Amount =   35.00m, Status = "Pending"   },
        new { Id = 3, Product = "Keyboard", Amount =   75.00m, Status = "Shipped"   }
    }));

// ── Health Check ─────────────────────────────────────────
// Gateway هر ۳۰ ثانیه این endpoint را چک می‌کند
// اگر خطا گرفت، این سرویس را از Load Balancing خارج می‌کند
app.MapGet("/health", () =>
    Results.Ok(new
    {
        Status  = "Healthy",
        Service = "OrderService",
        Time    = DateTime.UtcNow
    }));

app.Run();