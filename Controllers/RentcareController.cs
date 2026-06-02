using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Models;
using System.Security.Cryptography;
using System.Text;

namespace MvcMimarisi.Controllers;

public class RentcareController : Controller
{
    private readonly RentACarDbContext _context;

    public RentcareController(RentACarDbContext context)
    {
        _context = context;
    }

    // ─── Session helpers ───
    private int? GetLoggedInMemberId() => HttpContext.Session.GetInt32("MemberId");

    private async Task<Member?> GetLoggedInMemberAsync()
    {
        var id = GetLoggedInMemberId();
        if (id is null) return null;
        return await _context.Members.FindAsync(id.Value);
    }

    private void SetSession(Member member)
    {
        HttpContext.Session.SetInt32("MemberId", member.Id);
        HttpContext.Session.SetString("MemberEmail", member.Email);
        HttpContext.Session.SetString("MemberName", $"{member.FirstName} {member.LastName}");
        HttpContext.Session.SetString("MemberType", member.MembershipType);
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    // ─── Pages ───
    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Araclar()
    {
        var cars = await _context.Cars.Include(c => c.Brand).OrderBy(c => c.Brand!.Name).ToListAsync();
        return View(cars);
    }

    public async Task<IActionResult> AracDetay(int? id)
    {
        if (id is null) return NotFound();
        var car = await _context.Cars.Include(c => c.Brand).FirstOrDefaultAsync(c => c.Id == id);
        if (car is null) return NotFound();
        return View(car);
    }

    public IActionResult Kampanyalar() => View();
    public IActionResult Ofisler() => View();
    public IActionResult Hizmetler() => View();
    public IActionResult YurtDisi() => View();
    public IActionResult Rezervasyon() => View();

    // ─── UyeOl (Register) ───
    public IActionResult UyeOl() => View(new Member());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UyeOl(Member member)
    {
        if (!ModelState.IsValid)
            return View(member);

        if (await _context.Members.AnyAsync(m => m.Email == member.Email))
        {
            ModelState.AddModelError(nameof(member.Email), "Bu e-posta adresi zaten kayitli.");
            return View(member);
        }

        member.Password = HashPassword(member.Password);
        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        SetSession(member);
        TempData["Toast"] = $"Hosgeldiniz {member.FirstName} {member.LastName}! Uyeliginiz basariyla olusturuldu.";
        return RedirectToAction(nameof(Profil));
    }

    // ─── Kurumsal Giris ───
    public IActionResult KurumsalGiris() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KurumsalGiris(string email, string password, string? customerNumber)
    {
        var member = await _context.Members.FirstOrDefaultAsync(m => m.Email == email);
        if (member is null || member.Password != HashPassword(password))
        {
            TempData["LoginError"] = "E-posta veya sifre hatali.";
            return View();
        }

        SetSession(member);
        TempData["Toast"] = $"Hosgeldiniz! Kurumsal giris basarili.";
        return RedirectToAction(nameof(Profil));
    }

    // ─── Bireysel Giris ───
    public IActionResult BireyselGiris() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BireyselGiris(string email, string password)
    {
        var member = await _context.Members.FirstOrDefaultAsync(m => m.Email == email);
        if (member is null || member.Password != HashPassword(password))
        {
            TempData["LoginError"] = "E-posta veya sifre hatali.";
            return View();
        }

        SetSession(member);
        TempData["Toast"] = $"Hosgeldiniz! Bireysel giris basarili.";
        return RedirectToAction(nameof(Profil));
    }

    // ─── Cikis Yap ───
    public IActionResult CikisYap()
    {
        HttpContext.Session.Clear();
        TempData["Toast"] = "Oturumunuz kapatildi.";
        return RedirectToAction(nameof(Index));
    }

    // ─── Profil ───
    public async Task<IActionResult> Profil()
    {
        var member = await GetLoggedInMemberAsync();
        if (member is null)
        {
            TempData["LoginError"] = "Lutfen once giris yapin.";
            return RedirectToAction(nameof(BireyselGiris));
        }

        var rentals = await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c!.Brand)
            .Where(r => r.MemberId == member.Id)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync();

        ViewBag.Rentals = rentals;
        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProfilGuncelle(int id, string firstName, string lastName,
        string phone, DateTime? birthDate, string? address, string? licenseNumber, string? profilePhotoUrl)
    {
        var member = await _context.Members.FindAsync(id);
        if (member is null || GetLoggedInMemberId() != id)
            return RedirectToAction(nameof(BireyselGiris));

        member.FirstName = firstName;
        member.LastName = lastName;
        member.Phone = phone;
        member.BirthDate = birthDate;
        member.Address = address;
        member.LicenseNumber = licenseNumber;
        member.ProfilePhotoUrl = profilePhotoUrl;

        await _context.SaveChangesAsync();
        SetSession(member);
        TempData["Toast"] = "Profil bilgileriniz guncellendi.";
        return RedirectToAction(nameof(Profil));
    }

    // ─── Kirala (Rent a car from RENTCARE side) ───
    public async Task<IActionResult> Kirala(int? id)
    {
        var member = await GetLoggedInMemberAsync();
        if (member is null)
        {
            TempData["LoginError"] = "Arac kiralamak icin lutfen giris yapin.";
            return RedirectToAction(nameof(BireyselGiris));
        }

        if (id is null) return RedirectToAction(nameof(Araclar));
        var car = await _context.Cars.Include(c => c.Brand).FirstOrDefaultAsync(c => c.Id == id);
        if (car is null) return NotFound();
        if (!car.IsAvailable)
        {
            TempData["Toast"] = "Bu arac su anda kirada.";
            return RedirectToAction(nameof(Araclar));
        }

        ViewBag.Car = car;
        ViewBag.Member = member;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kirala(int carId, DateTime startDate, DateTime endDate)
    {
        var member = await GetLoggedInMemberAsync();
        if (member is null)
            return RedirectToAction(nameof(BireyselGiris));

        var car = await _context.Cars.Include(c => c.Brand).FirstOrDefaultAsync(c => c.Id == carId);
        if (car is null) return NotFound();

        if (endDate <= startDate)
        {
            ModelState.AddModelError("", "Bitis tarihi baslangic tarihinden sonra olmalidir.");
            ViewBag.Car = car;
            ViewBag.Member = member;
            return View();
        }

        var days = (endDate - startDate).Days;
        if (days < 1) days = 1;

        var rental = new Rental
        {
            CarId = car.Id,
            MemberId = member.Id,
            CustomerFullName = $"{member.FirstName} {member.LastName}",
            CustomerTcNumber = member.TcKimlikNo,
            StartDate = startDate,
            EndDate = endDate,
            TotalPrice = days * car.DailyPrice
        };

        car.IsAvailable = false;
        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();

        TempData["Toast"] = $"{car.Brand?.Name} {car.Model} basariyla kiralanmistir! Toplam: {rental.TotalPrice:N0} TL ({days} gun)";
        return RedirectToAction(nameof(Profil));
    }

    // ─── Admin: Musteriler ───
    public async Task<IActionResult> Musteriler()
    {
        var members = await _context.Members.OrderByDescending(m => m.Id).ToListAsync();
        return View(members);
    }

    // ─── Admin: Kiralamalar (with member info) ───
    public async Task<IActionResult> YoneticiKiralamalar()
    {
        var rentals = await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c!.Brand)
            .Include(r => r.Member)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync();
        return View(rentals);
    }
}
