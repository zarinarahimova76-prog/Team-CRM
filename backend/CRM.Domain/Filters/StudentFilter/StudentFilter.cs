using System.ComponentModel.DataAnnotations;

namespace CRM.Domain.Filters.StudentFilter;

public sealed class StudentFilter
{
    [MaxLength(100)]
    public string? SearchTerm { get; init; }
}
