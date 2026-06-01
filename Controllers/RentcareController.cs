using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMimarisi.Data;
using MvcMimarisi.Models;

namespace MvcMimarisi.Controllers;

public class RentcareController : Controller
{
    private readonly RentACarDbContext _context;

    public RentcareController(RentACarDbContext context)
    {
        _context = context;
    }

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

    public IActionResult Kampanyalar()
    {
        return View();
    }

    public IActionResult Ofisler()
    {
        return View();
    }

    public IActionResult Hizmetler()
    {
        return View();
    }

    public IActionResult YurtDisi()
    {
        return View();
    }

    public IActionResult Rezervasyon()
    {
        return View();
    }

    public IActionResult KurumsalGiris()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult KurumsalGiris(string email, string password, string? customerNumber)
    {
        TempData["Toast"] = $"Hosgeldiniz! Kurumsal giris basarili.";
        TempData["LoggedInUser"] = email;
        TempData["LoggedInType"] = "Kurumsal";
        return RedirectToAction(nameof(Profil));
    }

    public IActionResult BireyselGiris()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BireyselGiris(string email, string password)
    {
        TempData["Toast"] = $"Hosgeldiniz! Bireysel giris basarili.";
        TempData["LoggedInUser"] = email;
        TempData["LoggedInType"] = "Bireysel";
        return RedirectToAction(nameof(Profil));
    }

    public IActionResult Profil()
    {
        return View();
    }

    public IActionResult UyeOl()
    {
        return View(new Member());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UyeOl(Member member)
    {
        if (!ModelState.IsValid)
        {
            return View(member);
        }
        TempData["Toast"] = $"Hosgeldiniz {member.FirstName} {member.LastName}! Uyeliginiz basariyla olusturuldu.";
        return RedirectToAction(nameof(Index));
    }
}
