namespace CRM.Domain.Entities;

public sealed class DailyGrade
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public int GroupId { get; set; }

    public Guid TeacherUserId { get; set; }

    public DateOnly Date { get; set; }

    public int Score { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Students? Student { get; set; }

    public Subject? Subject { get; set; }

    public Group? Group { get; set; }
}
