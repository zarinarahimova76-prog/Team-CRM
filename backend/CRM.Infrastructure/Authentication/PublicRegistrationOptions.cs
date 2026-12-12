namespace CRM.Infrastructure.Authentication;

public sealed class PublicRegistrationOptions
{
    public const string SectionName = "Registration";

    public bool PublicStudentRegistrationEnabled { get; init; }
}
