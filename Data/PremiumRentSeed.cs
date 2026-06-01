using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Models;

namespace MvcMimarisi.Data;

/// <summary>
/// Juri sorusu: "HasData ile farki ne?" -> <see cref="RentACarDbContext.OnModelCreating"/> icindeki
/// <c>HasData</c> modelin parcasidir; bu metot ise bos bir veritabaninda <b>calisma aninda</b> ayni premium
/// filoyu garanti eder (cift kayit yok: <c>Brands.Any()</c> kontrolu).
/// </summary>
public static class PremiumRentSeed
{
    public static async Task EnsurePremiumFleetAsync(RentACarDbContext db)
    {
        if (await db.Brands.AnyAsync())
        {
            return;
        }

        // Markalar (Id sabit: FK tutarliligi)
        var bmw = new Brand { Id = 1, Name = "BMW" };
        var merc = new Brand { Id = 2, Name = "Mercedes-AMG" };
        var audi = new Brand { Id = 3, Name = "Audi" };

        db.Brands.AddRange(bmw, merc, audi);
        await db.SaveChangesAsync();

        db.Cars.AddRange(
            new Car
            {
                Id = 1,
                BrandId = 1,
                Model = "M4 Competition",
                Year = 2024,
                PlateNumber = "34 MBR 123",
                DailyPrice = 18500m,
                IsAvailable = true,
                HorsePower = 510,
                EngineCapacity = "2.993 cc",
                TransmissionType = "Otomatik (M Steptronic)",
                FuelType = "Benzin",
                Drivetrain = "Arkadan itis (RWD)",
                Acceleration0To100 = "3.5 sn",
                FrontImageUrl = "https://images.unsplash.com/photo-1747868328800-ccc6c7ed268f?auto=format&fit=crop&w=1600&q=85",
                RearImageUrl = "https://images.unsplash.com/photo-1747868329766-3f63cb760bb0?auto=format&fit=crop&w=1600&q=85",
                SideImageUrl = "https://images.unsplash.com/photo-1747868328800-ccc6c7ed268f?auto=format&fit=crop&w=1600&q=85",
                InteriorImageUrl = "https://images.unsplash.com/photo-1747868329766-3f63cb760bb0?auto=format&fit=crop&w=1600&q=85",
            },
            new Car
            {
                Id = 2,
                BrandId = 2,
                Model = "AMG GT",
                Year = 2023,
                PlateNumber = "06 GTG 911",
                DailyPrice = 22000m,
                IsAvailable = true,
                HorsePower = 476,
                EngineCapacity = "4.0 L V8 Biturbo",
                TransmissionType = "Otomatik (AMG SPEEDSHIFT)",
                FuelType = "Benzin",
                Drivetrain = "Arkadan itis (RWD)",
                Acceleration0To100 = "3.6 sn",
                FrontImageUrl = "https://images.unsplash.com/photo-1774066811800-448b846647a2?auto=format&fit=crop&w=1600&q=85",
                RearImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1600&q=85",
                SideImageUrl = "https://images.unsplash.com/photo-1774066811800-448b846647a2?auto=format&fit=crop&w=1600&q=85",
                InteriorImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1600&q=85",
            },
            new Car
            {
                Id = 3,
                BrandId = 3,
                Model = "RS6 Avant",
                Year = 2024,
                PlateNumber = "35 RS6 616",
                DailyPrice = 24500m,
                IsAvailable = true,
                HorsePower = 600,
                EngineCapacity = "4.0 L V8 TFSI",
                TransmissionType = "Otomatik (tiptronic)",
                FuelType = "Benzin",
                Drivetrain = "Quattro (4x4)",
                Acceleration0To100 = "3.4 sn",
                FrontImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=1600&q=85",
                RearImageUrl = "https://images.unsplash.com/photo-1744303865268-6be3c374f27a?auto=format&fit=crop&w=1600&q=85",
                SideImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=1600&q=85",
                InteriorImageUrl = "https://images.unsplash.com/photo-1744303865268-6be3c374f27a?auto=format&fit=crop&w=1600&q=85",
            });

        await db.SaveChangesAsync();
    }
}
