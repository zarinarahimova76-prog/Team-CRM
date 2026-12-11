using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;

namespace CRM.Domain.Interfaces;

public interface IStudentRepository
{
    Task<(List<Student> Students, int TotalCount)> GetStudentsAsync(
        StudentFilter filter,
        int pageNumber,
        int pageSize);

    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student> AddStudentAsync(Student student);
    Task<bool> UpdateStudentAsync(Student student);
    Task<bool> DeleteStudentAsync(int id);
}
