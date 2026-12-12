using System.ComponentModel.DataAnnotations;

namespace CRM.Application.Authentication;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Teacher = "Teacher";
    public const string Student = "Student";
}

public sealed class LoginRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(1), MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}

public sealed class StudentRegistrationRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(12), MaxLength(128)]
    public string Password { get; init; } = string.Empty;

    [Required, MinLength(32), MaxLength(128)]
    public string InvitationToken { get; init; } = string.Empty;
}

public sealed class AdminCreateUserRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(12), MaxLength(128)]
    public string TemporaryPassword { get; init; } = string.Empty;

    [Required]
    public string Role { get; init; } = string.Empty;

    public int? StudentId { get; init; }

    [Required, MaxLength(100)]
    public IReadOnlyCollection<int> GroupIds { get; init; } = Array.Empty<int>();
}

public sealed class CreateStudentInvitationRequest
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; init; }

    [Range(1, 168)]
    public int ExpiresInHours { get; init; } = 24;
}

public sealed record AuthUserResponse(Guid Id, string Email, IReadOnlyCollection<string> Roles);

public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAtUtc, AuthUserResponse User);

public sealed record StudentProfileResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    int GroupId);

public sealed record GroupSummaryResponse(int Id, string Name, string? Description, bool IsActive);

public sealed record StudentInvitationResponse(string InvitationToken, DateTimeOffset ExpiresAtUtc);

public sealed record ServiceResult<T>(bool Succeeded, T? Value, IReadOnlyList<string> Errors)
{
    public static ServiceResult<T> Success(T value) => new(true, value, Array.Empty<string>());

    public static ServiceResult<T> Failure(params string[] errors) => new(false, default, errors);
}
