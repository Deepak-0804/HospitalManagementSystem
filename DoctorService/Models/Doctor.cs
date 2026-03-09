using System.ComponentModel.DataAnnotations;

namespace DoctorService.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Specialty { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }
}
