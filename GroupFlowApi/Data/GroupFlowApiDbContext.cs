using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GroupFlowApi.Models;

namespace GroupFlowApi.Data;

public class GroupFlowApiDbContext : IdentityDbContext<IdentityUser>
{
    public GroupFlowApiDbContext(
        DbContextOptions<GroupFlowApiDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudentGroup> StudentGroups { get; set; } = null!;
    public DbSet<CourseSession> CourseSessions { get; set; } = null!;
    public DbSet<CourseMember> CourseMembers { get; set; } = null!;
    public DbSet<GroupMembership> GroupMemberships { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<GroupMembership>()
            .HasOne(m => m.CourseMember)
            .WithMany(c => c.GroupMemberships)
            .HasForeignKey(m => m.CourseMemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GroupMembership>()
            .HasOne(m => m.StudentGroup)
            .WithMany(g => g.GroupMemberships)
            .HasForeignKey(m => m.StudentGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GroupMembership>()
            .HasIndex(m => new
            {
                m.CourseMemberId,
                m.StudentGroupId
            })
            .IsUnique();
    }
}
