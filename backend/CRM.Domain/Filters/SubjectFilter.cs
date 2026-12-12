using System.ComponentModel.DataAnnotations;

namespace CRM.Domain.Filters;

public sealed class SubjectFilter
{
    [MaxLength(100)]
    public string? SearchTerm { get; init; }

    public int? GroupId { get; init; }
}
