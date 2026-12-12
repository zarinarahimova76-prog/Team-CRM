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
    }
}
