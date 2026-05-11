using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Models;

namespace MvcMimarisi.Data;

/// <summary>
/// Code-First veritabani baglami: Brand (1-N) Car (1-N) Rental iliskileri.
/// Seed veriler HasData ile gomuludur; uygulama ilk acildiginda tablolar bos kalmaz.
/// </summary>
public class RentACarDbContext : DbContext
{
    public RentACarDbContext(DbContextOptions<RentACarDbContext> options)
        : base(options)
    {
    }

    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Decimal hassasiyeti (SQLite metin olarak saklar; EF precision bilgisini snapshot'a yazar).
        modelBuilder.Entity<Car>()
            .Property(c => c.DailyPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Rental>()
            .Property(r => r.TotalPrice)
            .HasPrecision(18, 2);

        // Brand (1) ----< (N) Car : silinmeye karsi kiralama varsa marka silinemesin diye Restrict.
        modelBuilder.Entity<Car>()
            .HasOne(c => c.Brand)
            .WithMany(b => b.Cars)
            .HasForeignKey(c => c.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        // Car (1) ----< (N) Rental
        modelBuilder.Entity<Rental>()
            .HasOne(r => r.Car)
            .WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- HasData (talep): Markalar + premium araclar (BMW M4 / AMG GT / Audi RS6) ---
        // Not: Ilk kurulumda veri garantisi icin ayrica <see cref="PremiumRentSeed"/> calisir (bos DB).
        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "BMW" },
            new Brand { Id = 2, Name = "Mercedes-AMG" },
            new Brand { Id = 3, Name = "Audi" });

        modelBuilder.Entity<Car>().HasData(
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
                FrontImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1600&q=85",
                RearImageUrl = "https://images.unsplash.com/photo-1617814076367-b759c7d7e738?auto=format&fit=crop&w=1600&q=85",
                SideImageUrl = "https://images.unsplash.com/photo-1552519507-26140fea7608?auto=format&fit=crop&w=1600&q=85",
                InteriorImageUrl = "https://images.unsplash.com/photo-1549399542-7e98f912aa28?auto=format&fit=crop&w=1600&q=85",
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
                FrontImageUrl = "https://images.unsplash.com/photo-1614162692292-b26552e36b76?auto=format&fit=crop&w=1600&q=85",
                RearImageUrl = "https://images.unsplash.com/photo-1580273916550-e323be2ae537?auto=format&fit=crop&w=1600&q=85",
                SideImageUrl = "https://images.unsplash.com/photo-1544636331-e26879cd4d9b?auto=format&fit=crop&w=1600&q=85",
                InteriorImageUrl = "https://images.unsplash.com/photo-1563720223185-11003d516935?auto=format&fit=crop&w=1600&q=85",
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
                RearImageUrl = "https://images.unsplash.com/photo-1502877338535-766e1452684a?auto=format&fit=crop&w=1600&q=85",
                SideImageUrl = "https://images.unsplash.com/photo-1609521263047-f8f205293f24?auto=format&fit=crop&w=1600&q=85",
                InteriorImageUrl = "https://images.unsplash.com/photo-1489824904134-891ab64532f1?auto=format&fit=crop&w=1600&q=85",
            });
    }
}
