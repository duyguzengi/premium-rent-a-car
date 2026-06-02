using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Models;

namespace MvcMimarisi.Controllers;

/// <summary>
/// Arac CRUD. Listeleme/detayda Brand Include edilir (juri: navigation yukleme).
/// </summary>
public class CarsController : Controller
{
    private readonly RentACarDbContext _context;

    public CarsController(RentACarDbContext context)
    {
        _context = context;
    }

    private bool IsLoggedIn() => HttpContext.Session.GetInt32("MemberId") != null;

    public async Task<IActionResult> Index()
    {
        var cars = await _context.Cars
            .AsNoTracking()
            .Include(c => c.Brand)
            .OrderBy(c => c.Brand!.Name)
            .ThenBy(c => c.Model)
            .ToListAsync();

        return View(cars);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var car = await _context.Cars
            .AsNoTracking()
            .Include(c => c.Brand)
            .FirstOrDefaultAsync(m => m.Id == id);

        return car is null ? RedirectToAction(nameof(Index)) : View(car);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateBrandSelectAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(
            "Id,BrandId,Model,Year,PlateNumber,DailyPrice,IsAvailable,HorsePower,EngineCapacity,TransmissionType,FuelType,Drivetrain,Acceleration0To100,FrontImageUrl,RearImageUrl,SideImageUrl,InteriorImageUrl")]
        Car car)
    {
        NormalizePlate(car);
        if (!ModelState.IsValid)
        {
            await PopulateBrandSelectAsync(car.BrandId);
            return View(car);
        }

        _context.Add(car);
        await _context.SaveChangesAsync();
        TempData["Toast"] = "Arac eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var car = await _context.Cars.FindAsync(id);
        if (car is null)
        {
            return RedirectToAction(nameof(Index));
        }

        await PopulateBrandSelectAsync(car.BrandId);
        return View(car);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind(
            "Id,BrandId,Model,Year,PlateNumber,DailyPrice,IsAvailable,HorsePower,EngineCapacity,TransmissionType,FuelType,Drivetrain,Acceleration0To100,FrontImageUrl,RearImageUrl,SideImageUrl,InteriorImageUrl")]
        Car car)
    {
        if (id != car.Id)
        {
            return RedirectToAction(nameof(Index));
        }

        NormalizePlate(car);
        if (!ModelState.IsValid)
        {
            await PopulateBrandSelectAsync(car.BrandId);
            return View(car);
        }

        try
        {
            _context.Update(car);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await CarExistsAsync(car.Id))
            {
                return RedirectToAction(nameof(Index));
            }

            throw;
        }

        TempData["Toast"] = "Arac guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var car = await _context.Cars
            .AsNoTracking()
            .Include(c => c.Brand)
            .FirstOrDefaultAsync(m => m.Id == id);

        return car is null ? RedirectToAction(nameof(Index)) : View(car);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var car = await _context.Cars
            .Include(c => c.Rentals)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (car is null)
        {
            TempData["Toast"] = "Silinecek arac bulunamadi.";
            return RedirectToAction(nameof(Index));
        }

        if (car.Rentals.Count > 0)
        {
            TempData["Toast"] = "Bu araca ait kiralama kayitlari oldugu icin silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
        TempData["Toast"] = "Arac silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateBrandSelectAsync(object? selectedId = null)
    {
        var brands = await _context.Brands.AsNoTracking().OrderBy(b => b.Name).ToListAsync();
        ViewBag.BrandId = new SelectList(brands, "Id", "Name", selectedId);
    }

    private static void NormalizePlate(Car car)
    {
        // Plaka regex'i buyuk harf bekledigi icin kullanici girisini normalize ederiz.
        car.PlateNumber = car.PlateNumber.Trim().ToUpperInvariant();
    }

    private async Task<bool> CarExistsAsync(int id)
    {
        return await _context.Cars.AnyAsync(e => e.Id == id);
    }
}
