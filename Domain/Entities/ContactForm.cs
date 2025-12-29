using System.ComponentModel.DataAnnotations;

namespace ContactCase.Domain.Entities;

public enum Department
{
    Muhasebe = 1,
    TeknikDestek = 2,
    InsanKaynaklari = 3
}

public class ContactForm
{
    // Bu sınıf: formda ne toplanıyorsa aynısını temsil ediyor; validation'lar da burada.
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public Department Department { get; set; }

    [Required, StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
