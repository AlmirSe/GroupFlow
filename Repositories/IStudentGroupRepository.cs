using GroupFlow.Models;

namespace GroupFlow.Repositories;

public interface IStudentGroupRepository
{
    Task<List<StudentGroup>> GetByCourseAsync(
        int courseSessionId,
        string? groupNameSearch,
        string? projectTopicSearch);

    Task<StudentGroup?> GetByIdAsync(int id);

    Task<StudentGroup?> GetWithRelationsAsync(int id);

    Task AddAsync(StudentGroup studentGroup);

    Task UpdateAsync(StudentGroup studentGroup);

    Task DeleteAsync(StudentGroup studentGroup);

    Task<bool> MembershipExistsAsync(
        int courseMemberId,
        int studentGroupId);

    Task<GroupMembership?> GetMembershipAsync(
        int courseMemberId,
        int studentGroupId);

    Task<bool> MemberHasGroupInCourseAsync(
        int courseMemberId,
        int courseSessionId);

    Task<int> GetGroupMemberCountAsync(
        int studentGroupId);

    Task AddMembershipAsync(
        GroupMembership membership);

    Task RemoveMembershipAsync(
        GroupMembership membership);
}
