using GroupFlow.Data;
using GroupFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace GroupFlow.Repositories;

public class StudentGroupRepository : IStudentGroupRepository
{
    private readonly GroupFlowDbContext _context;

    public StudentGroupRepository(GroupFlowDbContext context)
    {
        _context = context;
    }

    // --------------------------------------------------
    // GET GROUPS + SEARCH/FILTER
    // --------------------------------------------------
    public async Task<List<StudentGroup>> GetByCourseAsync(
        int courseSessionId,
        string? groupNameSearch,
        string? projectTopicSearch)
    {
        var query = _context.StudentGroups
            .Include(g => g.Members)
            .Include(g => g.GroupMemberships)
            .Where(g => g.CourseSessionId == courseSessionId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(groupNameSearch))
        {
            query = query.Where(g =>
                g.GroupName.Contains(groupNameSearch));
        }

        if (!string.IsNullOrWhiteSpace(projectTopicSearch))
        {
            query = query.Where(g =>
                g.ProjectTopic.Contains(projectTopicSearch));
        }

        return await query.ToListAsync();
    }

    // --------------------------------------------------
    // GET GROUP BY ID
    // --------------------------------------------------
    public async Task<StudentGroup?> GetByIdAsync(int id)
    {
        return await _context.StudentGroups.FindAsync(id);
    }

    // --------------------------------------------------
    // GET GROUP WITH RELATIONS
    // --------------------------------------------------
    public async Task<StudentGroup?> GetWithRelationsAsync(int id)
    {
        return await _context.StudentGroups
            .Include(g => g.Members)
            .Include(g => g.GroupMemberships)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    // --------------------------------------------------
    // CREATE
    // --------------------------------------------------
    public async Task AddAsync(StudentGroup studentGroup)
    {
        _context.StudentGroups.Add(studentGroup);
        await _context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // UPDATE
    // --------------------------------------------------
    public async Task UpdateAsync(StudentGroup studentGroup)
    {
        var existingGroup = await _context.StudentGroups
        .FindAsync(studentGroup.Id);

        if (existingGroup == null)
        {
            throw new InvalidOperationException(
                $"StudentGroup with ID {studentGroup.Id} not found.");
        }
        existingGroup.GroupName = studentGroup.GroupName;
        existingGroup.ProjectTopic = studentGroup.ProjectTopic;
        await _context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // DELETE
    // --------------------------------------------------
    public async Task DeleteAsync(StudentGroup studentGroup)
    {
        if (studentGroup.GroupMemberships.Any())
        {
            _context.GroupMemberships.RemoveRange(
                studentGroup.GroupMemberships);
        }

        if (studentGroup.Members.Any())
        {
            _context.GroupMembers.RemoveRange(
                studentGroup.Members);
        }

        _context.StudentGroups.Remove(studentGroup);

        await _context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // CHECK MEMBERSHIP IN SPECIFIC GROUP
    // --------------------------------------------------
    public async Task<bool> MembershipExistsAsync(
        int courseMemberId,
        int studentGroupId)
    {
        return await _context.GroupMemberships.AnyAsync(m =>
            m.CourseMemberId == courseMemberId &&
            m.StudentGroupId == studentGroupId);
    }

    // --------------------------------------------------
    // GET MEMBERSHIP
    // --------------------------------------------------
    public async Task<GroupMembership?> GetMembershipAsync(
        int courseMemberId,
        int studentGroupId)
    {
        return await _context.GroupMemberships
            .FirstOrDefaultAsync(m =>
                m.CourseMemberId == courseMemberId &&
                m.StudentGroupId == studentGroupId);
    }

    // --------------------------------------------------
    // DOMAIN RULE:
    // CHECK IF MEMBER ALREADY HAS A GROUP IN THIS COURSE
    // --------------------------------------------------
    public async Task<bool> MemberHasGroupInCourseAsync(
        int courseMemberId,
        int courseSessionId)
    {
        return await _context.GroupMemberships
            .AnyAsync(m =>
                m.CourseMemberId == courseMemberId &&
                m.StudentGroup != null &&
                m.StudentGroup.CourseSessionId == courseSessionId);
    }

    // --------------------------------------------------
    // DOMAIN RULE:
    // GET NUMBER OF MEMBERS IN GROUP
    // --------------------------------------------------
    public async Task<int> GetGroupMemberCountAsync(
        int studentGroupId)
    {
        return await _context.GroupMemberships
            .CountAsync(m =>
                m.StudentGroupId == studentGroupId);
    }

    // --------------------------------------------------
    // ADD MEMBERSHIP
    // --------------------------------------------------
    public async Task AddMembershipAsync(
        GroupMembership membership)
    {
        _context.GroupMemberships.Add(membership);

        await _context.SaveChangesAsync();
    }

    // --------------------------------------------------
    // REMOVE MEMBERSHIP
    // --------------------------------------------------
    public async Task RemoveMembershipAsync(
        GroupMembership membership)
    {
        _context.GroupMemberships.Remove(membership);

        await _context.SaveChangesAsync();
    }
}
