using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// SQLite: Mac/Windows uyumlu tek dosya veritabani (universite demosu icin pratik).
var connectionString = builder.Configuration.GetConnectionString("PremiumRentSqlite")
    ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "premium_rentacar.db")}";

builder.Services.AddDbContext<RentACarDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Code-First: migration veya EnsureCreated ile DB olustur, sonra seed data ekle.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RentACarDbContext>();
    try
    {
        db.Database.Migrate();
    }
    catch
    {
        db.Database.EnsureCreated();
    }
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
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Rentcare}/{action=Index}/{id?}");

app.Run();
