using System.ComponentModel.DataAnnotations;

namespace SuleymanBerber.Models;

public sealed class Booking
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Adınızı yazın.")]
    [StringLength(70, MinimumLength = 2, ErrorMessage = "Ad 2-70 karakter olmalı.")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "Telefon numaranızı yazın.")]
    [RegularExpression(@"^\+?[0-9 ()-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası yazın.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Bir hizmet seçin.")]
    public string Service { get; set; } = "Randevu";

    [Required(ErrorMessage = "Tarih seçin.")]
    [DataType(DataType.Date)]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Saat seçin.")]
    public TimeOnly Time { get; set; }

    public string Status { get; set; } = "Bekliyor";
    public DateTime CreatedAt { get; set; }
}
