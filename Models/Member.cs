using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMimarisi.Models;

public class Member
{
    public int Id { get; set; }

    [Display(Name = "Ad")]
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Soyad")]
    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    [Required(ErrorMessage = "Telefon numarasi zorunludur.")]
    [Phone(ErrorMessage = "Gecerli bir telefon numarasi giriniz.")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "TC Kimlik No")]
    [Required(ErrorMessage = "TC Kimlik No zorunludur.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC Kimlik No tam olarak 11 rakamdan olusmalidir.")]
    [StringLength(11, MinimumLength = 11)]
    public string TcKimlikNo { get; set; } = string.Empty;

    [Display(Name = "Sifre")]
    [Required(ErrorMessage = "Sifre zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Sifre en az 6 karakter olmalidir.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [NotMapped]
    [Display(Name = "Sifre Tekrar")]
    [Required(ErrorMessage = "Sifre tekrari zorunludur.")]
    [Compare(nameof(Password), ErrorMessage = "Sifreler uyusmuyor.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Uyelik Tipi")]
    public string MembershipType { get; set; } = "Bireysel";

    [Display(Name = "Dogum Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }

    [Display(Name = "Adres")]
    [StringLength(300)]
    public string? Address { get; set; }

    [Display(Name = "Ehliyet No")]
    [StringLength(20)]
    public string? LicenseNumber { get; set; }

    [Display(Name = "Profil Fotografi URL")]
    [Url(ErrorMessage = "Gecerli bir URL giriniz.")]
    [StringLength(800)]
    public string? ProfilePhotoUrl { get; set; }
}
