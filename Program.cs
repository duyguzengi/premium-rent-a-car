using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// SQLite: Mac/Windows uyumlu tek dosya veritabani (universite demosu icin pratik).
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "premium_rentacar.db");
var connectionString = $"Data Source={dbPath}";

builder.Services.AddDbContext<RentACarDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Code-First: migration + bos DB ise premium filo seed (HasData ile ayni icerik).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RentACarDbContext>();
    db.Database.Migrate();
    PremiumRentSeed.EnsurePremiumFleetAsync(db).GetAwaiter().GetResult();
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseMiddleware<GlobalExceptionMiddleware>();
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
