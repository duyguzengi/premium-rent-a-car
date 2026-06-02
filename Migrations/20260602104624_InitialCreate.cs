using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MvcMimarisi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TcKimlikNo = table.Column<string>(type: "TEXT", maxLength: 11, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    MembershipType = table.Column<string>(type: "TEXT", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    LicenseNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    ProfilePhotoUrl = table.Column<string>(type: "TEXT", maxLength: 800, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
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
                    DailyPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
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
                    InteriorImageUrl = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false)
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
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MemberId = table.Column<int>(type: "INTEGER", nullable: true)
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
                    table.ForeignKey(
                        name: "FK_Rentals_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "BMW" },
                    { 2, "Mercedes-AMG" },
                    { 3, "Audi" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Acceleration0To100", "BrandId", "DailyPrice", "Drivetrain", "EngineCapacity", "FrontImageUrl", "FuelType", "HorsePower", "InteriorImageUrl", "IsAvailable", "Model", "PlateNumber", "RearImageUrl", "SideImageUrl", "TransmissionType", "Year" },
                values: new object[,]
                {
                    { 1, "3.5 sn", 1, 18500m, "Arkadan itis (RWD)", "2.993 cc", "https://images.unsplash.com/photo-1747868328800-ccc6c7ed268f?auto=format&fit=crop&w=1600&q=85", "Benzin", 510, "https://images.unsplash.com/photo-1747868329766-3f63cb760bb0?auto=format&fit=crop&w=1600&q=85", true, "M4 Competition", "34 MBR 123", "https://images.unsplash.com/photo-1747868329766-3f63cb760bb0?auto=format&fit=crop&w=1600&q=85", "https://images.unsplash.com/photo-1747868328800-ccc6c7ed268f?auto=format&fit=crop&w=1600&q=85", "Otomatik (M Steptronic)", 2024 },
                    { 2, "3.6 sn", 2, 22000m, "Arkadan itis (RWD)", "4.0 L V8 Biturbo", "https://images.unsplash.com/photo-1774066811800-448b846647a2?auto=format&fit=crop&w=1600&q=85", "Benzin", 476, "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1600&q=85", true, "AMG GT", "06 GTG 911", "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1600&q=85", "https://images.unsplash.com/photo-1774066811800-448b846647a2?auto=format&fit=crop&w=1600&q=85", "Otomatik (AMG SPEEDSHIFT)", 2023 },
                    { 3, "3.4 sn", 3, 24500m, "Quattro (4x4)", "4.0 L V8 TFSI", "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=1600&q=85", "Benzin", 600, "https://images.unsplash.com/photo-1744303865268-6be3c374f27a?auto=format&fit=crop&w=1600&q=85", true, "RS6 Avant", "35 RS6 616", "https://images.unsplash.com/photo-1744303865268-6be3c374f27a?auto=format&fit=crop&w=1600&q=85", "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=1600&q=85", "Otomatik (tiptronic)", 2024 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BrandId",
                table: "Cars",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_Email",
                table: "Members",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_CarId",
                table: "Rentals",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_MemberId",
                table: "Rentals",
                column: "MemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rentals");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Brands");
        }
    }
}
