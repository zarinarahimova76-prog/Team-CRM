using System.Security.Cryptography;
using System.Text;
using CRM.Application.Authentication;
using CRM.Domain.Entities;
using CRM.Infrastructure.Identity;
using CRM.Infrastructure.Persistence;
using CRM.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CRM.Infrastructure.Authentication;

public sealed class AuthService(
    AppDbContext dbContext,
    UserManager<AppUser> userManager,
    IOptions<PublicRegistrationOptions> registrationOptions,
    JwtTokenIssuer tokenIssuer) : IAuthService
{
    public async Task<ServiceResult<AuthResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return ServiceResult<AuthResponse>.Failure("Invalid email or password.");
        }

        if (!user.EmailConfirmed || await userManager.IsLockedOutAsync(user))
        {
            return ServiceResult<AuthResponse>.Failure("Invalid email or password.");
        }

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user);
            return ServiceResult<AuthResponse>.Failure("Invalid email or password.");
        }

        await userManager.ResetAccessFailedCountAsync(user);

        var response = await CreateAuthResponseAsync(user, cancellationToken);
        return ServiceResult<AuthResponse>.Success(response);
    }

    public async Task<ServiceResult<AuthResponse>> RegisterStudentAsync(
        StudentRegistrationRequest request,
        CancellationToken cancellationToken)
    {
        if (!registrationOptions.Value.PublicStudentRegistrationEnabled)
        {
            return ServiceResult<AuthResponse>.Failure("Student self-registration is disabled.");
        }

        var email = request.Email.Trim();
        var tokenHash = HashToken(request.InvitationToken);
        var invitation = await dbContext.StudentRegistrationInvites
            .Include(item => item.Student)
            .SingleOrDefaultAsync(item => item.TokenHash == tokenHash, cancellationToken);

        if (invitation?.Student is null || invitation.UsedAtUtc is not null || invitation.ExpiresAtUtc <= DateTime.UtcNow)
        {
            return ServiceResult<AuthResponse>.Failure("The student invitation is invalid or expired.");
        }

        if (!string.Equals(invitation.Student.Email.Trim(), email, StringComparison.OrdinalIgnoreCase)
            || invitation.Student.AppUserId is not null)
        {
            return ServiceResult<AuthResponse>.Failure("The invitation does not match an available student account.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };
        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return ServiceResult<AuthResponse>.Failure(createResult.Errors.Select(error => error.Description).ToArray());
        }

        var roleResult = await userManager.AddToRoleAsync(user, RoleNames.Student);
        if (!roleResult.Succeeded)
        {
            return ServiceResult<AuthResponse>.Failure(roleResult.Errors.Select(error => error.Description).ToArray());
        }

        invitation.Student.AppUserId = user.Id;
        invitation.UsedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var response = await CreateAuthResponseAsync(user, cancellationToken);
        return ServiceResult<AuthResponse>.Success(response);
    }

    public async Task<ServiceResult<AuthUserResponse>> GetUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null
            ? ServiceResult<AuthUserResponse>.Failure("User was not found.")
            : ServiceResult<AuthUserResponse>.Success(await ToUserResponseAsync(user));
    }

    public async Task<ServiceResult<AuthUserResponse>> CreateUserAsync(
        AdminCreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var role = request.Role.Trim();
        if (role is not (RoleNames.Teacher or RoleNames.Student))
        {
            return ServiceResult<AuthUserResponse>.Failure("Only Teacher and Student accounts can be created here.");
        }

        var groupIds = request.GroupIds.Distinct().ToArray();
        Students? student = null;
        if (role == RoleNames.Student)
        {
            if (request.StudentId is null || groupIds.Length > 0)
            {
                return ServiceResult<AuthUserResponse>.Failure("A Student account requires StudentId and cannot receive teacher groups.");
            }

            student = await dbContext.Students.SingleOrDefaultAsync(
                item => item.Id == request.StudentId.Value,
                cancellationToken);
            if (student is null)
            {
                return ServiceResult<AuthUserResponse>.Failure("Student record was not found.");
            }

            if (student.AppUserId is not null)
            {
                return ServiceResult<AuthUserResponse>.Failure("This student already has a user account.");
            }

            if (!string.Equals(student.Email.Trim(), request.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return ServiceResult<AuthUserResponse>.Failure("The account email must match the selected student record.");
            }
        }
        else if (request.StudentId is not null)
        {
            return ServiceResult<AuthUserResponse>.Failure("A Teacher account cannot be linked to a student record.");
        }

        if (groupIds.Length != request.GroupIds.Count)
        {
            return ServiceResult<AuthUserResponse>.Failure("GroupIds must not contain duplicates.");
        }

        if (role == RoleNames.Teacher && groupIds.Length > 0)
        {
            var existingGroupCount = await dbContext.Groups.CountAsync(group => groupIds.Contains(group.Id), cancellationToken);
            if (existingGroupCount != groupIds.Length)
            {
                return ServiceResult<AuthUserResponse>.Failure("One or more groups were not found.");
            }
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var email = request.Email.Trim();
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };
        var createResult = await userManager.CreateAsync(user, request.TemporaryPassword);
        if (!createResult.Succeeded)
        {
            return ServiceResult<AuthUserResponse>.Failure(createResult.Errors.Select(error => error.Description).ToArray());
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return ServiceResult<AuthUserResponse>.Failure(roleResult.Errors.Select(error => error.Description).ToArray());
        }

        if (student is not null)
        {
            student.AppUserId = user.Id;
        }

        if (role == RoleNames.Teacher)
        {
            foreach (var groupId in groupIds)
            {
                dbContext.TeacherGroups.Add(new TeacherGroup { TeacherUserId = user.Id, GroupId = groupId });
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ServiceResult<AuthUserResponse>.Success(await ToUserResponseAsync(user));
    }

    public async Task<ServiceResult<StudentInvitationResponse>> CreateStudentInvitationAsync(
        Guid createdByUserId,
        CreateStudentInvitationRequest request,
        CancellationToken cancellationToken)
    {
        var student = await dbContext.Students.SingleOrDefaultAsync(
            item => item.Id == request.StudentId,
            cancellationToken);
        if (student is null)
        {
            return ServiceResult<StudentInvitationResponse>.Failure("Student record was not found.");
        }

        if (student.AppUserId is not null)
        {
            return ServiceResult<StudentInvitationResponse>.Failure("This student already has a user account.");
        }

        var now = DateTime.UtcNow;
        var previousInvitations = await dbContext.StudentRegistrationInvites
            .Where(item => item.StudentId == student.Id && item.UsedAtUtc == null)
            .ToListAsync(cancellationToken);
        foreach (var previous in previousInvitations)
        {
            previous.UsedAtUtc = now;
        }

        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
        var expiresAt = now.AddHours(request.ExpiresInHours);
        dbContext.StudentRegistrationInvites.Add(new StudentRegistrationInvite
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            TokenHash = HashToken(rawToken),
            ExpiresAtUtc = expiresAt,
            CreatedByUserId = createdByUserId
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        return ServiceResult<StudentInvitationResponse>.Success(
            new StudentInvitationResponse(rawToken, new DateTimeOffset(expiresAt)));
    }

    public async Task<StudentProfileResponse?> GetStudentProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.Students
            .Where(student => student.AppUserId == userId)
            .Select(student => new StudentProfileResponse(
                student.Id,
                student.FirstName,
                student.LastName,
                student.Email,
                student.Phone,
                student.GroupId))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(AppUser user, CancellationToken cancellationToken)
    {
        var token = await tokenIssuer.IssueAsync(user, cancellationToken);
        var userResponse = await ToUserResponseAsync(user);
        return new AuthResponse(token.Token, token.ExpiresAtUtc, userResponse);
    }

    private async Task<AuthUserResponse> ToUserResponseAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new AuthUserResponse(user.Id, user.Email ?? string.Empty, roles.ToArray());
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
