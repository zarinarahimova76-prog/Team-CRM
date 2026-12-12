using System.ComponentModel.DataAnnotations;

namespace CRM.Application.DTOs.Student;

public class CreateStudentDto
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }
}
