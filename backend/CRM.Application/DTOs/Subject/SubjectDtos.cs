using System.ComponentModel.DataAnnotations;

namespace CRM.Application.DTOs.Subject;

public sealed class CreateSubjectDto
{
    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Range(1, int.MaxValue)]
    public int GroupId { get; init; }

    // Used by Admin. TeacherUserId is always taken from the JWT for Teacher requests.
    public Guid? TeacherUserId { get; init; }
}

public sealed class UpdateSubjectDto
{
    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Range(1, int.MaxValue)]
    public int GroupId { get; init; }

    // Used by Admin. TeacherUserId is immutable for Teacher requests.
    public Guid? TeacherUserId { get; init; }
}

public sealed record SubjectResponseDto(
    int Id,
    string Name,
    string? Description,
    int GroupId,
    Guid TeacherUserId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed class SubjectQueryDto
{
    [StringLength(100)]
    public string? SearchTerm { get; init; }

    public int? GroupId { get; init; }
}
