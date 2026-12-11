using CRM.Application.DTOs.Student;

namespace CRM.Application.Interfaces;

public interface IStudentService
{
    Task<PagedStudentsDto> GetStudentsAsync(string? searchTerm, int pageNumber, int pageSize);
    Task<StudentResponseDto?> GetStudentByIdAsync(int id);
    Task<StudentResponseDto> CreateStudentAsync(CreateStudentDto studentDto);
    Task<bool> UpdateStudentAsync(int id, UpdateStudentDto studentDto);
    Task<bool> DeleteStudentAsync(int id);
}
