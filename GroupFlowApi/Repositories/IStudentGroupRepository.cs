
using GroupFlowApi.Models;

namespace GroupFlowApi.Repositories;

public interface IStudentGroupRepository
{
    Task<List<StudentGroup>> GetAllAsync(
        int? courseSessionId,
        string? groupName,
        string? projectTopic);

    Task<StudentGroup?> GetByIdAsync(int id);

    Task<bool> CourseExistsAsync(int courseSessionId);

    Task<CourseMember?> GetCourseMemberAsync(int id);

    Task AddAsync(StudentGroup group);

    Task SaveChangesAsync();

    Task DeleteAsync(StudentGroup group);

    Task<bool> IsMemberOfGroupAsync(
        int courseMemberId,
        int groupId);

    Task<bool> IsMemberOfAnotherGroupInCourseAsync(
        int courseMemberId,
        int courseSessionId);

    Task<int> GetMemberCountAsync(int groupId);

    Task AddMembershipAsync(GroupMembership membership);

    Task<GroupMembership?> GetMembershipAsync(
        int groupId,
        int courseMemberId);

    Task RemoveMembershipAsync(GroupMembership membership);
}
