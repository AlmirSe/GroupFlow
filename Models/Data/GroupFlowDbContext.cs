using GroupFlow.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GroupFlow.Data;

public class GroupFlowDbContext : IdentityDbContext
{
    public GroupFlowDbContext(
        DbContextOptions<GroupFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudentGroup> StudentGroups { get; set; } = null!;

    public DbSet<CourseSession> CourseSessions { get; set; } = null!;

    public DbSet<CourseMember> CourseMembers { get; set; } = null!;

    public DbSet<GroupMember> GroupMembers { get; set; } = null!;

    public DbSet<GroupMembership> GroupMemberships { get; set; } = null!;
}
