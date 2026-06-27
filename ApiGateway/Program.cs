// ═══════════════════════════════════════════════════════════
// ApiGateway/Program.cs
// حداقلی‌ترین Gateway — فقط ۵ خط اصلی!
// ═══════════════════════════════════════════════════════════

var builder = WebApplication.CreateBuilder(args);

// ── خط ۱: YARP را ثبت کن ─────────────────────────────────
// LoadFromConfig → تنظیمات Route و Cluster از appsettings.json خوانده می‌شود
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// ── خط ۲: YARP را به pipeline اضافه کن ──────────────────
// بدون این خط، هیچ درخواستی به سرویس‌ها نمی‌رسد!
app.MapReverseProxy();

app.Run();