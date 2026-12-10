using Microsoft.EntityFrameworkCore;
using pasteBin.Models;
using pasteBin.Repositories;
using pasteBin.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersWithViews()
    // Property names as declared (PascalCase), as MVC 4 wrote them: the client reads PublishResponse.Id
    // (ClientApp/src/main.ts). The default camelCase would break publishing.
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddDbContext<PasteBinContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("db")));
builder.Services.AddScoped<ItemRepository>();

builder.Services.AddOptions<ExpiredPasteCleanupOptions>()
    .Bind(builder.Configuration.GetSection("ExpiredPasteCleanup"))
    .Validate(o => o.RunAt >= TimeSpan.Zero && o.RunAt < TimeSpan.FromDays(1),
        "ExpiredPasteCleanup:RunAt must be a time of day between 00:00:00 and 23:59:59.")
    .ValidateOnStart(); // a bad value stops startup with this message, not a crash later
builder.Services.AddHostedService<ExpiredPasteCleanup>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Copy}/{action=Index}/{id?}");

app.Run();
