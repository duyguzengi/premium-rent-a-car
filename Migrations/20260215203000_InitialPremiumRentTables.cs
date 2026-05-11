using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MvcMimarisi.Data;

#nullable disable

namespace MvcMimarisi.Migrations;

/// <summary>
/// Code-First ilk sema: Brand (1-N) Car (1-N) Rental.
/// Seed verisi <see cref="RentACarDbContext.OnModelCreating"/> icindeki HasData + calisma aninda <see cref="PremiumRentSeed"/> ile garanti edilir.
/// </summary>
[DbContext(typeof(RentACarDbContext))]
[Migration("20260215203000_InitialPremiumRentTables")]
public class InitialPremiumRentTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Brands",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Brands", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cars",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BrandId = table.Column<int>(type: "INTEGER", nullable: false),
                Model = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Year = table.Column<int>(type: "INTEGER", nullable: false),
                PlateNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                DailyPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                HorsePower = table.Column<int>(type: "INTEGER", nullable: false),
                EngineCapacity = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                TransmissionType = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                FuelType = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Drivetrain = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Acceleration0To100 = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                FrontImageUrl = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false),
                RearImageUrl = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false),
                SideImageUrl = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false),
                InteriorImageUrl = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cars", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cars_Brands_BrandId",
                    column: x => x.BrandId,
                    principalTable: "Brands",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Rentals",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CarId = table.Column<int>(type: "INTEGER", nullable: false),
                CustomerFullName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                CustomerTcNumber = table.Column<string>(type: "TEXT", maxLength: 11, nullable: false),
                StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                TotalPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rentals", x => x.Id);
                table.ForeignKey(
                    name: "FK_Rentals_Cars_CarId",
                    column: x => x.CarId,
                    principalTable: "Cars",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cars_BrandId",
            table: "Cars",
            column: "BrandId");

        migrationBuilder.CreateIndex(
            name: "IX_Rentals_CarId",
            table: "Rentals",
            column: "CarId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Rentals");
        migrationBuilder.DropTable(name: "Cars");
        migrationBuilder.DropTable(name: "Brands");
    }
}
