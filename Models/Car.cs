using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMimarisi.Models;

/// <summary>
/// Kiralanabilir arac. Brand ile 1-N, Rental ile 1-N iliskidedir.
/// </summary>
public class Car
{
    public int Id { get; set; }

    [Display(Name = "Marka")]
    [Required(ErrorMessage = "Marka secimi zorunludur.")]
    public int BrandId { get; set; }

    [ForeignKey(nameof(BrandId))]
    public Brand? Brand { get; set; }

    [Display(Name = "Model")]
    [Required(ErrorMessage = "Model adi zorunludur.")]
    [StringLength(120, ErrorMessage = "Model adi en fazla 120 karakter olabilir.")]
    public string Model { get; set; } = string.Empty;

    [Display(Name = "Model Yili")]
    [Required(ErrorMessage = "Model yili zorunludur.")]
    [Range(1990, 2035, ErrorMessage = "Model yili 1990 ile 2035 arasinda olmalidir.")]
    public int Year { get; set; }

    /// <summary>
    /// Turkiye plaka formati ornegi: 34 ABC 123 (iki rakam, bosluk, 1-3 harf, bosluk, 2-4 rakam).
    /// </summary>
    [Display(Name = "Plaka")]
    [Required(ErrorMessage = "Plaka zorunludur.")]
    [RegularExpression(
        @"^\d{2}\s[A-ZÇĞİÖŞÜ]{1,3}\s\d{2,4}$",
        ErrorMessage = "Plaka formati gecersiz. Ornek: 34 ABC 123 (buyuk harf, tek bosluklar).")]
    [StringLength(20, ErrorMessage = "Plaka en fazla 20 karakter olabilir.")]
    public string PlateNumber { get; set; } = string.Empty;

    [Display(Name = "Gunluk Kiralama Bedeli (TL)")]
    [Required(ErrorMessage = "Gunluk kiralama bedeli zorunludur.")]
    [Range(500, 100000, ErrorMessage = "Gunluk fiyat 500 ile 100000 TL arasinda olmalidir.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal DailyPrice { get; set; }

    [Display(Name = "Musait mi?")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Motor Gucu (HP)")]
    [Required(ErrorMessage = "Motor gucu zorunludur.")]
    [Range(50, 2000, ErrorMessage = "Beygir gucu 50 ile 2000 arasinda olmalidir.")]
    public int HorsePower { get; set; }

    [Display(Name = "Motor Hacmi")]
    [Required(ErrorMessage = "Motor hacmi zorunludur.")]
    [StringLength(40, ErrorMessage = "Motor hacmi en fazla 40 karakter olabilir.")]
    public string EngineCapacity { get; set; } = string.Empty;

    [Display(Name = "Sanziman")]
    [Required(ErrorMessage = "Sanziman tipi zorunludur.")]
    [StringLength(40, ErrorMessage = "Sanziman tipi en fazla 40 karakter olabilir.")]
    public string TransmissionType { get; set; } = string.Empty;

    [Display(Name = "Yakit Tipi")]
    [Required(ErrorMessage = "Yakit tipi zorunludur.")]
    [StringLength(40, ErrorMessage = "Yakit tipi en fazla 40 karakter olabilir.")]
    public string FuelType { get; set; } = string.Empty;

    [Display(Name = "Cekis")]
    [Required(ErrorMessage = "Cekis tipi zorunludur.")]
    [StringLength(60, ErrorMessage = "Cekis tipi en fazla 60 karakter olabilir.")]
    public string Drivetrain { get; set; } = string.Empty;

    [Display(Name = "0-100 km/h")]
    [Required(ErrorMessage = "0-100 hizlanma bilgisi zorunludur.")]
    [StringLength(30, ErrorMessage = "Hizlanma bilgisi en fazla 30 karakter olabilir.")]
    public string Acceleration0To100 { get; set; } = string.Empty;

    [Display(Name = "On Gorsel URL")]
    [Required(ErrorMessage = "On gorsel baglantisi zorunludur.")]
    [Url(ErrorMessage = "Gecerli bir URL giriniz.")]
    [StringLength(800)]
    public string FrontImageUrl { get; set; } = string.Empty;

    [Display(Name = "Arka Gorsel URL")]
    [Required(ErrorMessage = "Arka gorsel baglantisi zorunludur.")]
    [Url(ErrorMessage = "Gecerli bir URL giriniz.")]
    [StringLength(800)]
    public string RearImageUrl { get; set; } = string.Empty;

    [Display(Name = "Yan Gorsel URL")]
    [Required(ErrorMessage = "Yan gorsel baglantisi zorunludur.")]
    [Url(ErrorMessage = "Gecerli bir URL giriniz.")]
    [StringLength(800)]
    public string SideImageUrl { get; set; } = string.Empty;

    [Display(Name = "Ic Mekan Gorsel URL")]
    [Required(ErrorMessage = "Ic mekan gorsel baglantisi zorunludur.")]
    [Url(ErrorMessage = "Gecerli bir URL giriniz.")]
    [StringLength(800)]
    public string InteriorImageUrl { get; set; } = string.Empty;

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
