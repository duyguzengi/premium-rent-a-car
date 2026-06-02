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
    public DbSet<Member> Members => Set<Member>();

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

        // Member (1) ----< (N) Rental (optional)
        modelBuilder.Entity<Rental>()
            .HasOne(r => r.Member)
            .WithMany()
            .HasForeignKey(r => r.MemberId)
            .OnDelete(DeleteBehavior.SetNull);

        // Member: unique email
        modelBuilder.Entity<Member>()
            .HasIndex(m => m.Email)
            .IsUnique();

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
    }
}
