// OrderService/Program.cs — نسخه با Instance ID
// برای تست Load Balancing، Instance ID را در response نشان می‌دهیم

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Instance ID از Environment Variable خوانده می‌شود
var instanceId = Environment.GetEnvironmentVariable("INSTANCE_ID") ?? "default";

app.MapGet("/orders", () =>
    Results.Ok(new
    {
        Instance = instanceId,  // ← این خط برای تست Load Balancing
        Orders = new[]
        {
            new { Id = 1, Product = "Laptop", Amount = 2500.00m }
        }
    }));

app.MapGet("/health", () =>
    Results.Ok(new { Status = "Healthy", Instance = instanceId }));

app.Run();