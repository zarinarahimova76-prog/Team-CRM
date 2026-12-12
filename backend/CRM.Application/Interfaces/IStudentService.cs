using CRM.Application.DTOs.Student;
using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;

namespace CRM.Application.Interfaces;

public enum StudentOperationStatus
{
    Succeeded,
    NotFound,
    Forbidden,
    GroupNotFound,
    IdentityAccountLinked
}

public sealed record StudentOperationResult<T>(StudentOperationStatus Status, T? Value)
{
    public static StudentOperationResult<T> Success(T value) => new(StudentOperationStatus.Succeeded, value);

    public static StudentOperationResult<T> Failure(StudentOperationStatus status) => new(status, default);
}

public interface IStudentService
{
    Task<PagedStudentsDto?> GetStudentsAsync(
        StudentFilter filter,
        int pageNumber,
        int pageSize,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<StudentResponseDto?> GetStudentByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<StudentOperationResult<StudentResponseDto>> CreateStudentAsync(
        CreateStudentDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<StudentOperationResult<StudentResponseDto>> UpdateStudentAsync(
        int id,
        UpdateStudentDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<StudentOperationResult<bool>> DeleteStudentAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);
}
