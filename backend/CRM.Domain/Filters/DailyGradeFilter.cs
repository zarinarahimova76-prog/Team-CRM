namespace CRM.Domain.Filters;

public sealed class DailyGradeFilter
{
    public int? GroupId { get; init; }

    public int? StudentId { get; init; }

    public int? SubjectId { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}
