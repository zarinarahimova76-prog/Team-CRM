namespace CRM.Domain.Entities;

public enum StudentAccessRole
{
    Admin,
    Teacher,
    Student
}

public sealed record StudentAccessContext(Guid UserId, StudentAccessRole Role);

public enum StudentMutationStatus
{
    Succeeded,
    NotFound,
    Forbidden,
    GroupNotFound,
    IdentityAccountLinked
}
