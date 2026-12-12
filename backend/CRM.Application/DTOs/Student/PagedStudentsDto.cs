namespace CRM.Application.DTOs.Student;

public class PagedStudentsDto
{
    public List<StudentResponseDto> Students { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
