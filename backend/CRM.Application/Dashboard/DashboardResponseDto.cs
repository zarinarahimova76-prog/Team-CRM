namespace CRM.Application.Dashboard;

/// <summary>Contains summary counts for the student management dashboard.</summary>
public sealed record DashboardResponseDto(
    int TotalStudents,
    int TotalGroups,
    int ActiveGroups,
    int StudentsWithoutGroup);
