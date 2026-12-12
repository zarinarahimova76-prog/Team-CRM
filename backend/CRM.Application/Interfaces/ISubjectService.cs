using CRM.Application.DTOs.Subject;
using CRM.Application.DTOs.Grade;
using CRM.Domain.Entities;
using CRM.Domain.Filters;

namespace CRM.Application.Interfaces;

public interface ISubjectService
{
    Task<IReadOnlyList<SubjectResponseDto>> GetSubjectsAsync(
        SubjectFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<SubjectResponseDto?> GetSubjectByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<SubjectResponseDto>> CreateSubjectAsync(
        CreateSubjectDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<SubjectResponseDto>> UpdateSubjectAsync(
        int id,
        UpdateSubjectDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<bool>> DeleteSubjectAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);
}
