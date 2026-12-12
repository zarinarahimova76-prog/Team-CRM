using CRM.Domain.Entities;
using CRM.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Group> Groups => Set<Group>();

    public DbSet<Students> Students => Set<Students>();

    public DbSet<TeacherGroup> TeacherGroups => Set<TeacherGroup>();

    public DbSet<StudentRegistrationInvite> StudentRegistrationInvites => Set<StudentRegistrationInvite>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<DailyGrade> DailyGrades => Set<DailyGrade>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Group>(entity =>
        {
            entity.HasKey(group => group.Id);
            entity.Property(group => group.Name).HasMaxLength(200).IsRequired();
            entity.Property(group => group.Description).HasMaxLength(2000);
        });

        builder.Entity<Students>(entity =>
        {
            entity.ToTable("Students");
            entity.HasKey(student => student.Id);
            entity.Property(student => student.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(student => student.LastName).HasMaxLength(100).IsRequired();
            entity.Property(student => student.Email).HasMaxLength(256).IsRequired();
            entity.Property(student => student.Phone).HasMaxLength(50);
            entity.HasIndex(student => student.Email);
            entity.HasIndex(student => student.AppUserId).IsUnique();
            entity.HasOne(student => student.Group)
                .WithMany(group => group.Students)
                .HasForeignKey(student => student.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(student => student.AppUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<TeacherGroup>(entity =>
        {
            entity.HasKey(link => new { link.TeacherUserId, link.GroupId });
            entity.HasOne(link => link.Group)
                .WithMany(group => group.TeacherGroups)
                .HasForeignKey(link => link.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(link => link.TeacherUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<StudentRegistrationInvite>(entity =>
        {
            entity.HasKey(invite => invite.Id);
            entity.Property(invite => invite.TokenHash).HasMaxLength(64).IsRequired();
            entity.HasIndex(invite => invite.TokenHash).IsUnique();
            entity.HasIndex(invite => new { invite.StudentId, invite.UsedAtUtc });
            entity.HasOne(invite => invite.Student)
                .WithMany()
                .HasForeignKey(invite => invite.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(invite => invite.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Subject>(entity =>
        {
            entity.ToTable("Subjects");
            entity.HasKey(subject => subject.Id);
            entity.Property(subject => subject.Name).HasMaxLength(200).IsRequired();
            entity.Property(subject => subject.Description).HasMaxLength(2000);
            entity.Property(subject => subject.CreatedAtUtc).IsRequired();
            entity.Property(subject => subject.UpdatedAtUtc).IsRequired();
            entity.HasAlternateKey(subject => new { subject.Id, subject.GroupId, subject.TeacherUserId });
            entity.HasIndex(subject => new { subject.GroupId, subject.Name });
            entity.HasIndex(subject => subject.TeacherUserId);
            entity.HasOne(subject => subject.Group)
                .WithMany()
                .HasForeignKey(subject => subject.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(subject => subject.TeacherUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<TeacherGroup>()
                .WithMany()
                .HasForeignKey(subject => new { subject.TeacherUserId, subject.GroupId })
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DailyGrade>(entity =>
        {
            entity.ToTable("DailyGrades", table =>
            {
                table.HasCheckConstraint("CK_DailyGrades_Score_Range", "\"Score\" >= 0 AND \"Score\" <= 5");
                table.HasCheckConstraint(
                    "CK_DailyGrades_Date_Monday_To_Saturday",
                    "EXTRACT(ISODOW FROM \"Date\") BETWEEN 1 AND 6");
            });
            entity.HasKey(grade => grade.Id);
            entity.Property(grade => grade.Date).IsRequired();
            entity.Property(grade => grade.Score).IsRequired();
            entity.Property(grade => grade.Comment).HasMaxLength(2000);
            entity.Property(grade => grade.CreatedAtUtc).IsRequired();
            entity.Property(grade => grade.UpdatedAtUtc).IsRequired();
            entity.HasIndex(grade => new { grade.StudentId, grade.SubjectId, grade.Date }).IsUnique();
            entity.HasIndex(grade => new { grade.GroupId, grade.Date });
            entity.HasIndex(grade => new { grade.TeacherUserId, grade.Date });
            entity.HasOne(grade => grade.Student)
                .WithMany()
                .HasForeignKey(grade => grade.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(grade => grade.Subject)
                .WithMany(subject => subject.DailyGrades)
                .HasForeignKey(grade => new { grade.SubjectId, grade.GroupId, grade.TeacherUserId })
                .HasPrincipalKey(subject => new { subject.Id, subject.GroupId, subject.TeacherUserId })
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(grade => grade.Group)
                .WithMany()
                .HasForeignKey(grade => grade.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(grade => grade.TeacherUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
