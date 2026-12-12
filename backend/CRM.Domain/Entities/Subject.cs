namespace CRM.Domain.Entities;

public sealed class Subject
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int GroupId { get; set; }

    public Guid TeacherUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Group? Group { get; set; }

    public ICollection<DailyGrade> DailyGrades { get; set; } = new List<DailyGrade>();
}
