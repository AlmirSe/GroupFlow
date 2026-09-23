using Microsoft.EntityFrameworkCore;
using GroupFlowApi.Models;

namespace GroupFlowApi.Data;

public class GroupFlowApiDbContext : DbContext
{
    public GroupFlowApiDbContext(
        DbContextOptions<GroupFlowApiDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudentGroup> StudentGroups { get; set; }
}