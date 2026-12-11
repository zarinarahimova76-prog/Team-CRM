using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;
using CRM.Domain.Interfaces;
using CRM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Student> Students, int TotalCount)> GetStudentsAsync(
        StudentFilter filter,
        int pageNumber,
        int pageSize)
    {
        var students = _context.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.Trim();

            students = students.Where(student =>
                student.FirstName.Contains(searchTerm) ||
                student.LastName.Contains(searchTerm) ||
                student.Phone.Contains(searchTerm));
        }

        var totalCount = await students.CountAsync();

        var result = await students
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (result, totalCount);
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _context.Students.FindAsync(id);
    }

    public async Task<bool> AddStudentAsync(Student student)
    {
        _context.Students.Add(student);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateStudentAsync(Student student)
    {
        _context.Students.Update(student);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return false;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }
}
