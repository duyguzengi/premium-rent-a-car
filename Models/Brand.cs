using System.ComponentModel.DataAnnotations;

namespace MvcMimarisi.Models;

/// <summary>
/// Arac markasi (ornegin BMW, Mercedes-AMG, Audi).
/// Bir markanin birden fazla araci olabilir (1-N iliski).
/// </summary>
public class Brand
{
    public int Id { get; set; }

    [Display(Name = "Marka Adi")]
    [Required(ErrorMessage = "Marka adi zorunludur.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Marka adi 2 ile 80 karakter arasinda olmalidir.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Navigation: bu markaya bagli tum araclar.
    /// </summary>
    public ICollection<Car> Cars { get; set; } = new List<Car>();
}
