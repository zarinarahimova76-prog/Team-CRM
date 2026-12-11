using CRM.Application.DTOs.Student;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;
using CRM.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace CRM.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IMemoryCache _cache;

    public StudentService(IStudentRepository studentRepository, IMemoryCache cache)
    {
        _studentRepository = studentRepository;
        _cache = cache;
    }

    public async Task<PagedStudentsDto> GetStudentsAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize)
    {
        var filter = new StudentFilter { SearchTerm = searchTerm };
        var result = await _studentRepository.GetStudentsAsync(filter, pageNumber, pageSize);
        var studentDtos = new List<StudentResponseDto>();

        foreach (var student in result.Students)
        {
            studentDtos.Add(ToResponseDto(student));
        }

        return new PagedStudentsDto
        {
            Students = studentDtos,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize)
        };
    }

    public async Task<StudentResponseDto?> GetStudentByIdAsync(int id)
    {
        var cacheKey = "student_" + id;

        if (_cache.TryGetValue(cacheKey, out StudentResponseDto? cachedStudent))
        {
            return cachedStudent;
        }

        var student = await _studentRepository.GetStudentByIdAsync(id);

        if (student == null)
        {
            return null;
        }

        var studentDto = ToResponseDto(student);
        _cache.Set(cacheKey, studentDto, TimeSpan.FromMinutes(1));
        return studentDto;
    }

    public async Task<StudentResponseDto> CreateStudentAsync(CreateStudentDto studentDto)
    {
        var student = new Student
        {
            FirstName = studentDto.FirstName.Trim(),
            LastName = studentDto.LastName.Trim(),
            DateOfBirth = studentDto.DateOfBirth,
            Email = studentDto.Email ?? string.Empty,
            Phone = studentDto.Phone.Trim(),
            GroupId = studentDto.GroupId
        };

        var savedStudent = await _studentRepository.AddStudentAsync(student);
        return ToResponseDto(savedStudent);
    }

    public async Task<bool> UpdateStudentAsync(int id, UpdateStudentDto studentDto)
    {
        var student = await _studentRepository.GetStudentByIdAsync(id);

        if (student == null)
        {
            return false;
        }

        student.FirstName = studentDto.FirstName.Trim();
        student.LastName = studentDto.LastName.Trim();
        student.DateOfBirth = studentDto.DateOfBirth;
        student.Email = studentDto.Email ?? string.Empty;
        student.Phone = studentDto.Phone.Trim();
        student.GroupId = studentDto.GroupId;

        var updated = await _studentRepository.UpdateStudentAsync(student);
        _cache.Remove("student_" + id);
        return updated;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var deleted = await _studentRepository.DeleteStudentAsync(id);

        if (deleted)
        {
            _cache.Remove("student_" + id);
        }

        return deleted;
    }

    private StudentResponseDto ToResponseDto(Student student)
    {
        return new StudentResponseDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
            Email = student.Email,
            Phone = student.Phone,
            GroupId = student.GroupId
        };
    }
}
