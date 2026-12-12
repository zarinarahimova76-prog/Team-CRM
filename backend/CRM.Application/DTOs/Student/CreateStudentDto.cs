using System.ComponentModel.DataAnnotations;

namespace CRM.Application.DTOs.Student;

public sealed class CreateStudentDto
{
    [Required, StringLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; init; } = string.Empty;

    public DateOnly? DateOfBirth { get; init; }

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, Phone, StringLength(50)]
    public string Phone { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int GroupId { get; init; }
}
