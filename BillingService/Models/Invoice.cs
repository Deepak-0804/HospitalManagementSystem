using System.ComponentModel.DataAnnotations;

namespace BillingService.Models;

public class Invoice
{
    public int Id { get; set; }

    [Required]
    public int AppointmentId { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    [Range(0.01, 9999999)]
    public decimal Amount { get; set; }

    [Required, MaxLength(5)]
    public string Currency { get; set; } = "USD";

    public DateTime DueDate { get; set; }

    [Required, MaxLength(40)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
