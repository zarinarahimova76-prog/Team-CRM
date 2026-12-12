namespace CRM.Application.Authentication;

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<ServiceResult<AuthResponse>> RegisterStudentAsync(
        StudentRegistrationRequest request,
        CancellationToken cancellationToken);

    Task<ServiceResult<AuthUserResponse>> GetUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<ServiceResult<AuthUserResponse>> CreateUserAsync(
        AdminCreateUserRequest request,
        CancellationToken cancellationToken);

    Task<ServiceResult<StudentInvitationResponse>> CreateStudentInvitationAsync(
        Guid createdByUserId,
        CreateStudentInvitationRequest request,
        CancellationToken cancellationToken);

    Task<StudentProfileResponse?> GetStudentProfileAsync(Guid userId, CancellationToken cancellationToken);
}
