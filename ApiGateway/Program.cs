// ═══════════════════════════════════════════════════════════
// ApiGateway/Program.cs — سطح ۲
// JWT Auth + Rate Limiting + Serilog + Correlation ID
// ═══════════════════════════════════════════════════════════
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Serilog;

// ── Serilog: Logging ساختاریافته ────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/gateway-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(); // جایگزین default logger

// ── JWT Authentication ────────────────────────────────────
// Gateway token را با Public Key verify می‌کند
// نیازی به call به Identity Server برای هر request نیست (Stateless)
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer           = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],

            ValidateAudience         = true,
            ValidAudience            = builder.Configuration["Jwt:Audience"],

            ValidateLifetime         = true,    // انقضاء token چک می‌شود

            ValidateIssuerSigningKey = true,
            IssuerSigningKey         =
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!))
                { KeyId = "yarp-key-1" }
        };

        // لاگ کردن خطاهای auth
        options.Events =
            new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Log.Warning("JWT failed: {Err}", ctx.Exception.Message);
                return Task.CompletedTask;
            }
        };
    });

// ── Authorization Policies ────────────────────────────────
builder.Services.AddAuthorization(options =>
{
    // هر کاربر login شده
    options.AddPolicy("AuthenticatedUser",
        p => p.RequireAuthenticatedUser());

    // فقط ادمین‌ها
    options.AddPolicy("AdminOnly",
        p => p.RequireClaim("role", "admin"));
});

// ── Rate Limiting ─────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    // برای همه endpoint‌ها: ۱۰۰ در دقیقه
    options.AddFixedWindowLimiter("global", opt =>
    {
        opt.Window      = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 100;
        opt.QueueLimit  = 10;
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    // برای orders: سخت‌گیرانه‌تر — ۲۰ در دقیقه
    options.AddFixedWindowLimiter("orders-limit", opt =>
    {
        opt.Window      = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 20;
        opt.QueueLimit  = 0; // بدون صف — فوری رد
    });

    // وقتی limit رد شد
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (ctx, token) =>
    {
        Log.Warning("Rate limit exceeded: {IP}",
            ctx.HttpContext.Connection.RemoteIpAddress);
        ctx.HttpContext.Response.Headers["Retry-After"] = "60";
        await ctx.HttpContext.Response.WriteAsJsonAsync(
            new { Error = "RateLimitExceeded", RetryAfterSeconds = 60 },
            token);
    };
});

// ── YARP ─────────────────────────────────────────────────
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────
// ترتیب مهم است! Rate Limit → Auth → Authorization → YARP
app.UseSerilogRequestLogging(o =>
    o.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} → {StatusCode} ({Elapsed:0}ms)");

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// YARP با Middleware سفارشی Correlation ID
app.MapReverseProxy(pipeline =>
{
    pipeline.Use(async (ctx, next) =>
    {
        // اگر کلاینت Correlation ID فرستاد، همان را استفاده کن
        // وگرنه یکی بساز
        var cid = ctx.Request.Headers["X-Correlation-Id"]
                      .FirstOrDefault()
                  ?? Guid.NewGuid().ToString("N")[..8];

        ctx.Request.Headers["X-Correlation-Id"]  = cid;
        ctx.Response.Headers["X-Correlation-Id"] = cid;

        await next();
    });
});

// Endpoint اطلاعات Gateway
app.MapGet("/_info", () => new
{
    Service = "ApiGateway",
    Version = "2.0",
    Time    = DateTime.UtcNow
});

app.Run();