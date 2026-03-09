using System.ComponentModel.DataAnnotations;

namespace PatientService.Models;

public class Patient
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string MedicalRecordNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }
}
