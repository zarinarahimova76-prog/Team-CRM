using CRM.Application.DTOs.Student;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Interfaces;
using CRM.Domain.Filters.StudentFilter;

namespace CRM.Application.Services;

public sealed class StudentService(IStudentRepository studentRepository) : IStudentService
{
    public async Task<PagedStudentsDto?> GetStudentsAsync(
        StudentFilter filter,
        int pageNumber,
        int pageSize,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageStudents(accessContext.Role)
            || pageNumber < 1
            || pageSize is < 1 or > 100
            || (long)(pageNumber - 1) * pageSize > int.MaxValue)
        {
            return null;
        }

        var result = await studentRepository.GetStudentsAsync(
            filter,
            pageNumber,
            pageSize,
            accessContext,
            cancellationToken);
        var totalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);

        return new PagedStudentsDto
        {
            Students = result.Students.Select(ToResponseDto).ToArray(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    public async Task<StudentResponseDto?> GetStudentByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageStudents(accessContext.Role))
        {
            return null;
        }

        var student = await studentRepository.GetStudentByIdAsync(id, accessContext, cancellationToken);
        return student is null ? null : ToResponseDto(student);
    }

    public async Task<StudentOperationResult<StudentResponseDto>> CreateStudentAsync(
        CreateStudentDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageStudents(accessContext.Role))
        {
            return StudentOperationResult<StudentResponseDto>.Failure(StudentOperationStatus.Forbidden);
        }

        var groupStatus = await ValidateGroupAccessAsync(request.GroupId, accessContext, cancellationToken);
        if (groupStatus is not null)
        {
            return StudentOperationResult<StudentResponseDto>.Failure(groupStatus.Value);
        }

        var student = new Students
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            GroupId = request.GroupId
        };

        await studentRepository.AddStudentAsync(student, cancellationToken);
        return StudentOperationResult<StudentResponseDto>.Success(ToResponseDto(student));
    }

    public async Task<StudentOperationResult<StudentResponseDto>> UpdateStudentAsync(
        int id,
        UpdateStudentDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageStudents(accessContext.Role))
        {
            return StudentOperationResult<StudentResponseDto>.Failure(StudentOperationStatus.Forbidden);
        }

        var student = await studentRepository.GetStudentByIdAsync(id, accessContext, cancellationToken);
        if (student is null)
        {
            return StudentOperationResult<StudentResponseDto>.Failure(StudentOperationStatus.NotFound);
        }

        var groupStatus = await ValidateGroupAccessAsync(request.GroupId, accessContext, cancellationToken);
        if (groupStatus is not null)
        {
            return StudentOperationResult<StudentResponseDto>.Failure(groupStatus.Value);
        }

        student.FirstName = request.FirstName.Trim();
        student.LastName = request.LastName.Trim();
        student.DateOfBirth = request.DateOfBirth;
        student.Email = request.Email.Trim();
        student.Phone = request.Phone.Trim();
        student.GroupId = request.GroupId;

        await studentRepository.SaveStudentAsync(student, cancellationToken);
        return StudentOperationResult<StudentResponseDto>.Success(ToResponseDto(student));
    }

    public async Task<StudentOperationResult<bool>> DeleteStudentAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageStudents(accessContext.Role))
        {
            return StudentOperationResult<bool>.Failure(StudentOperationStatus.Forbidden);
        }

        var status = await studentRepository.DeleteStudentAsync(id, accessContext, cancellationToken);
        return status switch
        {
            StudentMutationStatus.Succeeded => StudentOperationResult<bool>.Success(true),
            StudentMutationStatus.NotFound => StudentOperationResult<bool>.Failure(StudentOperationStatus.NotFound),
            StudentMutationStatus.IdentityAccountLinked => StudentOperationResult<bool>.Failure(StudentOperationStatus.IdentityAccountLinked),
            StudentMutationStatus.Forbidden => StudentOperationResult<bool>.Failure(StudentOperationStatus.Forbidden),
            _ => StudentOperationResult<bool>.Failure(StudentOperationStatus.NotFound)
        };
    }

    private async Task<StudentOperationStatus?> ValidateGroupAccessAsync(
        int groupId,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!await studentRepository.GroupExistsAsync(groupId, cancellationToken))
        {
            return StudentOperationStatus.GroupNotFound;
        }

        if (accessContext.Role == StudentAccessRole.Teacher
            && !await studentRepository.TeacherHasGroupAsync(accessContext.UserId, groupId, cancellationToken))
        {
            return StudentOperationStatus.Forbidden;
        }

        return null;
    }

    private static bool CanManageStudents(StudentAccessRole role) =>
        role is StudentAccessRole.Admin or StudentAccessRole.Teacher;

    private static StudentResponseDto ToResponseDto(Students student) => new()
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
