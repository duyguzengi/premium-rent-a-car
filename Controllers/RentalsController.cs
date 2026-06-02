using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Models;

namespace MvcMimarisi.Controllers;

/// <summary>
/// Kiralama CRUD. Liste sorgusu Include + ThenInclude ile marka bilgisini tek sorguda getirir.
/// </summary>
public class RentalsController : Controller
{
    private readonly RentACarDbContext _context;
    private readonly ILogger<RentalsController> _logger;

    public RentalsController(RentACarDbContext context, ILogger<RentalsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private bool IsLoggedIn() => HttpContext.Session.GetInt32("MemberId") != null;

    public async Task<IActionResult> Index()
    {
        try
        {
            // Juri sorusu: "Neden ThenInclude?" -> Rental -> Car -> Brand zincirini eager load eder; N+1 sorgu engellenir.
            var rentals = await _context.Rentals
                .AsNoTracking()
                .Include(r => r.Car)
                .ThenInclude(c => c!.Brand)
                .OrderByDescending(r => r.StartDate)
                .ToListAsync();

            return View(rentals);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kiralama listesi yuklenirken hata olustu.");
            TempData["Toast"] = "Kiralama listesi yuklenirken bir hata olustu.";
            return View(new List<Rental>());
        }
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var rental = await _context.Rentals
                .AsNoTracking()
                .Include(r => r.Car)
                .ThenInclude(c => c!.Brand)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (rental is null)
            {
                TempData["Toast"] = "Kiralama bulunamadi.";
                return RedirectToAction(nameof(Index));
            }

            return View(rental);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kiralama detayi yuklenirken hata olustu. Id: {Id}", id);
            TempData["Toast"] = "Kiralama detayi yuklenirken bir hata olustu.";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Create()
    {
        var anyAvailable = await _context.Cars.AnyAsync(c => c.IsAvailable);
        ViewBag.NoCars = !anyAvailable;
        await PopulateAvailableCarsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,CarId,CustomerFullName,CustomerTcNumber,StartDate,EndDate")]
        Rental rental)
    {
        // 1) Dogrulama: DataAnnotations + model state
        if (!ModelState.IsValid)
        {
            await PopulateAvailableCarsAsync(rental.CarId);
            return View(rental);
        }

        // 2) Tarih mantigi: bitis baslangictan sonra olmali (gun sayisi icin kritik).
        if (rental.EndDate <= rental.StartDate)
        {
            ModelState.AddModelError(nameof(rental.EndDate), "Bitis tarihi baslangic tarihinden sonra olmalidir.");
            await PopulateAvailableCarsAsync(rental.CarId);
            return View(rental);
        }

        var car = await _context.Cars.FirstOrDefaultAsync(c => c.Id == rental.CarId);
        if (car is null)
        {
            ModelState.AddModelError(nameof(rental.CarId), "Secilen arac bulunamadi.");
            await PopulateAvailableCarsAsync(rental.CarId);
            return View(rental);
        }

        // 3) Musaitlik: kiralanabilir arac kontrolu (is kurali).
        if (!car.IsAvailable)
        {
            ModelState.AddModelError(nameof(rental.CarId), "Bu arac su anda musait degil.");
            await PopulateAvailableCarsAsync(rental.CarId);
            return View(rental);
        }

        // 4) Toplam fiyat: gun sayisi * gunluk fiyat (backend hesabi; client manipule edemez).
        var days = Math.Max(1, (rental.EndDate.Date - rental.StartDate.Date).Days);
        rental.TotalPrice = days * car.DailyPrice;

        try
        {
            // 5) Kayit + araci musait degil yap (ayni anda baska kiralama engeli).
            car.IsAvailable = false;
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();

            TempData["Toast"] = $"Kiralama olusturuldu. Toplam: {rental.TotalPrice:N2} TL ({days} gun).";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Kiralama olusturulurken veritabani hatasi olustu.");
            ModelState.AddModelError(string.Empty, "Kiralama kaydedilirken bir hata olustu. Lutfen tekrar deneyin.");
            await PopulateAvailableCarsAsync(rental.CarId);
            return View(rental);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var rental = await _context.Rentals
            .Include(r => r.Car)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rental is null)
        {
            return RedirectToAction(nameof(Index));
        }

        await PopulateAllCarsAsync(rental.CarId);
        return View(rental);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,CarId,CustomerFullName,CustomerTcNumber,StartDate,EndDate")]
        Rental rental)
    {
        if (id != rental.Id)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            await PopulateAllCarsAsync(rental.CarId);
            return View(rental);
        }

        if (rental.EndDate <= rental.StartDate)
        {
            ModelState.AddModelError(nameof(rental.EndDate), "Bitis tarihi baslangic tarihinden sonra olmalidir.");
            await PopulateAllCarsAsync(rental.CarId);
            return View(rental);
        }

        try
        {
            var existing = await _context.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.Id == rental.Id);
            if (existing is null)
            {
                TempData["Toast"] = "Guncellenmek istenen kiralama bulunamadi.";
                return RedirectToAction(nameof(Index));
            }

            var newCar = await _context.Cars.FirstOrDefaultAsync(c => c.Id == rental.CarId);
            if (newCar is null)
            {
                ModelState.AddModelError(nameof(rental.CarId), "Secilen arac bulunamadi.");
                await PopulateAllCarsAsync(rental.CarId);
                return View(rental);
            }

            // Arac degistiyse eskiyi musait yap, yeniyi kontrol et
            if (existing.CarId != rental.CarId)
            {
                if (!newCar.IsAvailable)
                {
                    ModelState.AddModelError(nameof(rental.CarId), "Secilen yeni arac musait degil.");
                    await PopulateAllCarsAsync(rental.CarId);
                    return View(rental);
                }

                if (existing.Car is not null)
                {
                    existing.Car.IsAvailable = true;
                }

                newCar.IsAvailable = false;
            }

            var days = Math.Max(1, (rental.EndDate.Date - rental.StartDate.Date).Days);
            rental.TotalPrice = days * newCar.DailyPrice;

            existing.CarId = rental.CarId;
            existing.CustomerFullName = rental.CustomerFullName;
            existing.CustomerTcNumber = rental.CustomerTcNumber;
            existing.StartDate = rental.StartDate;
            existing.EndDate = rental.EndDate;
            existing.TotalPrice = rental.TotalPrice;

            await _context.SaveChangesAsync();
            TempData["Toast"] = "Kiralama guncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await RentalExistsAsync(rental.Id))
            {
                TempData["Toast"] = "Guncellenmek istenen kiralama artik mevcut degil.";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogWarning("Kiralama guncellenirken esZamanlilik catismasi. Id: {Id}", rental.Id);
            ModelState.AddModelError(string.Empty, "Kayit baska bir kullanici tarafindan degistirilmis. Lutfen tekrar deneyin.");
            await PopulateAllCarsAsync(rental.CarId);
            return View(rental);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Kiralama guncellenirken veritabani hatasi olustu. Id: {Id}", rental.Id);
            ModelState.AddModelError(string.Empty, "Kiralama guncellenirken bir hata olustu. Lutfen tekrar deneyin.");
            await PopulateAllCarsAsync(rental.CarId);
            return View(rental);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var rental = await _context.Rentals
            .AsNoTracking()
            .Include(r => r.Car)
            .ThenInclude(c => c!.Brand)
            .FirstOrDefaultAsync(m => m.Id == id);

        return rental is null ? RedirectToAction(nameof(Index)) : View(rental);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var rental = await _context.Rentals
                .Include(r => r.Car)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rental is null)
            {
                TempData["Toast"] = "Silinecek kiralama bulunamadi.";
                return RedirectToAction(nameof(Index));
            }

            // Kiralama silinince arac tekrar kiralanabilir olmali (is kurali).
            if (rental.Car is not null)
            {
                rental.Car.IsAvailable = true;
            }

            _context.Rentals.Remove(rental);
            await _context.SaveChangesAsync();
            TempData["Toast"] = "Kiralama silindi ve arac tekrar musait yapildi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Kiralama silinirken veritabani hatasi olustu. Id: {Id}", id);
            TempData["Toast"] = "Kiralama silinirken bir hata olustu.";
            return RedirectToAction(nameof(Index));
        }
    }

    private async Task PopulateAvailableCarsAsync(object? selectedId = null)
    {
        var cars = await _context.Cars
            .AsNoTracking()
            .Where(c => c.IsAvailable)
            .Include(c => c.Brand)
            .OrderBy(c => c.Brand!.Name)
            .ThenBy(c => c.Model)
            .ToListAsync();

        var list = cars.Select(c => new
        {
            c.Id,
            Label = $"{c.Brand!.Name} {c.Model} ({c.PlateNumber})",
        });

        ViewBag.CarId = new SelectList(list, "Id", "Label", selectedId);
    }

    private async Task PopulateAllCarsAsync(object? selectedId = null)
    {
        var cars = await _context.Cars
            .AsNoTracking()
            .Include(c => c.Brand)
            .OrderBy(c => c.Brand!.Name)
            .ThenBy(c => c.Model)
            .ToListAsync();

        var list = cars.Select(c => new
        {
            c.Id,
            Label = $"{c.Brand!.Name} {c.Model} ({c.PlateNumber}){(c.IsAvailable ? " [Musait]" : string.Empty)}",
        });

        ViewBag.CarId = new SelectList(list, "Id", "Label", selectedId);
    }

    private async Task<bool> RentalExistsAsync(int id)
    {
        return await _context.Rentals.AnyAsync(e => e.Id == id);
    }
}
