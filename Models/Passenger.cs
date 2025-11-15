using System.ComponentModel.DataAnnotations;

namespace BiletRezervasyonSistemi.Models;

// Yolcu bilgileri modeli
public class Passenger
{
    [Required(ErrorMessage = "Ad alanı zorunludur.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2-50 karakter arasında olmalıdır.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad alanı zorunludur.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad 2-50 karakter arasında olmalıdır.")]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta alanı zorunludur.")]
    [EmailAddress(ErrorMessage = "E-posta adresi geçerli değil")]
    [Display(Name = "E-posta")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "TC Kimlik No boş bırakılamaz")]
    [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "TC Kimlik No 11 haneli olmalıdır.")]
    [Display(Name = "TC Kimlik No")]
    public string TCKimlikNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon alanı zorunludur.")]
    [RegularExpression(@"^[0-9]{10,11}$", ErrorMessage = "Telefon numarası 10-11 haneli olmalıdır.")]
    [Display(Name = "Telefon")]
    public string Telefon { get; set; } = string.Empty;
}

