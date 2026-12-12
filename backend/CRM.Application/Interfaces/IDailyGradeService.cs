using CRM.Application.DTOs.Grade;
using CRM.Domain.Entities;
using CRM.Domain.Filters;

namespace CRM.Application.Interfaces;

public interface IDailyGradeService
{
    Task<AssessmentOperationResult<IReadOnlyList<DailyGradeResponseDto>>> GetGradesAsync(
        DailyGradeFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<IReadOnlyList<DailyGradeResponseDto>>> GetStudentGradesAsync(
        int studentId,
        DailyGradeFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<DailyGradeResponseDto>> CreateGradeAsync(
        CreateDailyGradeDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<DailyGradeResponseDto>> UpdateGradeAsync(
        int id,
        UpdateDailyGradeDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssessmentOperationResult<bool>> DeleteGradeAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);
}
