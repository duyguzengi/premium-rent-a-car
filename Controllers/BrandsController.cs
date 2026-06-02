using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Models;

namespace MvcMimarisi.Controllers;

/// <summary>
/// Marka CRUD. Is kurali: bagli arac varsa silmeye izin verilmez (veri butunlugu).
/// </summary>
public class BrandsController : Controller
{
    private readonly RentACarDbContext _context;

    public BrandsController(RentACarDbContext context)
    {
        _context = context;
    }

    private bool IsLoggedIn() => HttpContext.Session.GetInt32("MemberId") != null;

    public async Task<IActionResult> Index()
    {
        return View(await _context.Brands.AsNoTracking().OrderBy(b => b.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var brand = await _context.Brands
            .AsNoTracking()
            .Include(b => b.Cars)
            .FirstOrDefaultAsync(m => m.Id == id);

        return brand is null ? RedirectToAction(nameof(Index)) : View(brand);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name")] Brand brand)
    {
        if (!ModelState.IsValid)
        {
            return View(brand);
        }

        _context.Add(brand);
        await _context.SaveChangesAsync();
        TempData["Toast"] = "Marka basariyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var brand = await _context.Brands.FindAsync(id);
        return brand is null ? RedirectToAction(nameof(Index)) : View(brand);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Brand brand)
    {
        if (id != brand.Id)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(brand);
        }

        try
        {
            _context.Update(brand);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await BrandExistsAsync(brand.Id))
            {
                return RedirectToAction(nameof(Index));
            }

            throw;
        }

        TempData["Toast"] = "Marka guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var brand = await _context.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        return brand is null ? RedirectToAction(nameof(Index)) : View(brand);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var brand = await _context.Brands
            .Include(b => b.Cars)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (brand is null)
        {
            TempData["Toast"] = "Silinecek marka bulunamadi.";
            return RedirectToAction(nameof(Index));
        }

        if (brand.Cars.Count > 0)
        {
            TempData["Toast"] = "Bu markaya bagli araclar oldugu icin silinemez. Once araclari silin veya tasiyin.";
            return RedirectToAction(nameof(Index));
        }

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();
        TempData["Toast"] = "Marka silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> BrandExistsAsync(int id)
    {
        return await _context.Brands.AnyAsync(e => e.Id == id);
    }
}
