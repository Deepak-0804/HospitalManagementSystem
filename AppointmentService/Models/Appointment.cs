using System.ComponentModel.DataAnnotations;

namespace AppointmentService.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required, MaxLength(40)]
    public string Status { get; set; } = "Scheduled";

    [MaxLength(500)]
    public string? Notes { get; set; }
}
