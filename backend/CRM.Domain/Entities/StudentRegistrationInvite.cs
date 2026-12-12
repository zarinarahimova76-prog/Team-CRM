namespace CRM.Domain.Entities;

public class StudentRegistrationInvite
{
    public Guid Id { get; set; }

    public int StudentId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? UsedAtUtc { get; set; }

    public Guid CreatedByUserId { get; set; }

    public Students? Student { get; set; }
}
