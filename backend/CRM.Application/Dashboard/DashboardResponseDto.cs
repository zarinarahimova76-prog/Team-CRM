namespace CRM.Application.Dashboard;

/// <summary>Summary counts displayed on the student management dashboard.</summary>
public sealed record DashboardResponseDto(
    int TotalStudents,
    int TotalGroups,
    int ActiveGroups,
    int StudentsWithoutGroup);
