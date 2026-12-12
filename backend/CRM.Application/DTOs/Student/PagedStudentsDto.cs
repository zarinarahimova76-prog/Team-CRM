namespace CRM.Application.DTOs.Student;

public sealed class PagedStudentsDto
{
    public IReadOnlyList<StudentResponseDto> Students { get; init; } = Array.Empty<StudentResponseDto>();

    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }
}
