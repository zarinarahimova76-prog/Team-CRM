namespace CRM.Domain.Entities;

public class TeacherGroup
{
    public Guid TeacherUserId { get; set; }

    public int GroupId { get; set; }

    public Group? Group { get; set; }
}
