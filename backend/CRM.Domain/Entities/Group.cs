namespace CRM.Domain.Entities;

public class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Students> Students { get; set; } = new List<Students>();

    public ICollection<TeacherGroup> TeacherGroups { get; set; } = new List<TeacherGroup>();
}
