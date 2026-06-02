using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMimarisi.Models;

/// <summary>
/// Kiralama kaydi. Bir aracin birden fazla kiralama gecmisi olabilir (1-N).
/// </summary>
public class Rental
{
    public int Id { get; set; }

    [Display(Name = "Arac")]
    [Required(ErrorMessage = "Arac secimi zorunludur.")]
    public int CarId { get; set; }

    [ForeignKey(nameof(CarId))]
    public Car? Car { get; set; }

    [Display(Name = "Musteri Ad Soyad")]
    [Required(ErrorMessage = "Musteri adi soyadi zorunludur.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Ad soyad 3 ile 120 karakter arasinda olmalidir.")]
    public string CustomerFullName { get; set; } = string.Empty;

    [Display(Name = "TC Kimlik No")]
    [Required(ErrorMessage = "TC kimlik numarasi zorunludur.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC kimlik numarasi tam olarak 11 rakamdan olusmalidir.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC kimlik numarasi tam olarak 11 karakter olmalidir.")]
    public string CustomerTcNumber { get; set; } = string.Empty;

    [Display(Name = "Baslangic Tarihi")]
    [Required(ErrorMessage = "Baslangic tarihi zorunludur.")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Display(Name = "Bitis Tarihi")]
    [Required(ErrorMessage = "Bitis tarihi zorunludur.")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Display(Name = "Toplam Tutar (TL)")]
    [Range(0, 10_000_000, ErrorMessage = "Toplam tutar gecerli aralikta olmalidir.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Uye")]
    public int? MemberId { get; set; }

    [ForeignKey(nameof(MemberId))]
    public Member? Member { get; set; }
}
