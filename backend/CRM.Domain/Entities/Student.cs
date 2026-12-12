namespace CRM.Domain.Entities;

public class Students
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public Group? Group { get; set; }

    public Guid? AppUserId { get; set; }
}
