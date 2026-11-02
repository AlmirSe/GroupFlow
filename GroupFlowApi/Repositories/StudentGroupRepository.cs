using GroupFlowApi.Data;
using GroupFlowApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroupFlowApi.Repositories;

public class StudentGroupRepository : IStudentGroupRepository
{
    private readonly GroupFlowApiDbContext _context;

    public StudentGroupRepository(GroupFlowApiDbContext context)
    {
        _context = context;
    }

    public async Task<List<StudentGroup>> GetAllAsync(
        int? courseSessionId,
        string? groupName,
        string? projectTopic)
    {
        var query = _context.StudentGroups
            .AsNoTracking()
            .Include(g => g.GroupMemberships)
                .ThenInclude(m => m.CourseMember)
            .AsQueryable();

        if (courseSessionId.HasValue)
        {
            query = query.Where(g =>
                g.CourseSessionId == courseSessionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(groupName))
        {
            query = query.Where(g =>
                g.GroupName.Contains(groupName));
        }

        if (!string.IsNullOrWhiteSpace(projectTopic))
        {
            query = query.Where(g =>
                g.ProjectTopic.Contains(projectTopic));
        }

        return await query.ToListAsync();
    }

    public async Task<StudentGroup?> GetByIdAsync(int id)
    {
        return await _context.StudentGroups
            .Include(g => g.GroupMemberships)
                .ThenInclude(m => m.CourseMember)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<bool> CourseExistsAsync(int courseSessionId)
    {
        return await _context.CourseSessions
            .AnyAsync(c => c.Id == courseSessionId);
    }

    public async Task<CourseMember?> GetCourseMemberAsync(int id)
    {
        return await _context.CourseMembers
            .FindAsync(id);
    }

    public async Task AddAsync(StudentGroup group)
    {
        await _context.StudentGroups.AddAsync(group);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(StudentGroup group)
    {
        _context.StudentGroups.Remove(group);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsMemberOfGroupAsync(
        int courseMemberId,
        int groupId)
    {
        return await _context.GroupMemberships.AnyAsync(m =>
            m.CourseMemberId == courseMemberId &&
            m.StudentGroupId == groupId);
    }

    public async Task<bool> IsMemberOfAnotherGroupInCourseAsync(
        int courseMemberId,
        int courseSessionId)
    {
        return await _context.GroupMemberships.AnyAsync(m =>
            m.CourseMemberId == courseMemberId &&
            m.StudentGroup != null &&
            m.StudentGroup.CourseSessionId == courseSessionId);
    }

    public async Task<int> GetMemberCountAsync(int groupId)
    {
        return await _context.GroupMemberships
            .CountAsync(m => m.StudentGroupId == groupId);
    }

    public async Task AddMembershipAsync(GroupMembership membership)
    {
        await _context.GroupMemberships.AddAsync(membership);
        await _context.SaveChangesAsync();
    }

    public async Task<GroupMembership?> GetMembershipAsync(
        int groupId,
        int courseMemberId)
    {
        return await _context.GroupMemberships
            .FirstOrDefaultAsync(m =>
                m.StudentGroupId == groupId &&
                m.CourseMemberId == courseMemberId);
    }

    public async Task RemoveMembershipAsync(GroupMembership membership)
    {
        _context.GroupMemberships.Remove(membership);
        await _context.SaveChangesAsync();
    }
}
