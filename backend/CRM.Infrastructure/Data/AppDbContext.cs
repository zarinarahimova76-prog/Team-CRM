using CRM.Infrastructure.Auth;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Students> Students => Set<Students>();

    public DbSet<Group> Groups => Set<Group>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Students>(entity =>
        {
            entity.ToTable("Students");
            entity.Property<int>("Id");
            entity.HasKey("Id");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("Groups");
            entity.Property<int>("Id");
            entity.HasKey("Id");
            entity.Property<bool>("IsActive");
        });
    }
}
