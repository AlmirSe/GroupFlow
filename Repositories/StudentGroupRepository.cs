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

    public async Task<List<StudentGroup>> GetByCourseAsync(int courseSessionId)
    {
        return await _context.StudentGroups
            .Include(g => g.Members)
            .Include(g => g.GroupMemberships)
            .Where(g => g.CourseSessionId == courseSessionId)
            .ToListAsync();
    }

    public async Task<StudentGroup?> GetByIdAsync(int id)
    {
        return await _context.StudentGroups.FindAsync(id);
    }

    public async Task<StudentGroup?> GetWithRelationsAsync(int id)
    {
        return await _context.StudentGroups
            .Include(g => g.Members)
            .Include(g => g.GroupMemberships)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task AddAsync(StudentGroup studentGroup)
    {
        _context.StudentGroups.Add(studentGroup);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(StudentGroup studentGroup)
    {
        _context.StudentGroups.Update(studentGroup);
        await _context.SaveChangesAsync();
    }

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

    public async Task<bool> MembershipExistsAsync(
        int courseMemberId,
        int studentGroupId)
    {
        return await _context.GroupMemberships.AnyAsync(m =>
            m.CourseMemberId == courseMemberId &&
            m.StudentGroupId == studentGroupId);
    }

    public async Task<GroupMembership?> GetMembershipAsync(
        int courseMemberId,
        int studentGroupId)
    {
        return await _context.GroupMemberships
            .FirstOrDefaultAsync(m =>
                m.CourseMemberId == courseMemberId &&
                m.StudentGroupId == studentGroupId);
    }

    public async Task AddMembershipAsync(GroupMembership membership)
    {
        _context.GroupMemberships.Add(membership);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveMembershipAsync(GroupMembership membership)
    {
        _context.GroupMemberships.Remove(membership);
        await _context.SaveChangesAsync();
    }
}
