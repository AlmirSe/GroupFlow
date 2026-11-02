namespace GroupFlowApi.DTOs;

public class StudentGroupDto
{
    public int Id { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public string ProjectTopic { get; set; } = string.Empty;

    public int CourseSessionId { get; set; }

    // The students in this group (the N:M relation via GroupMembership).
    public List<GroupMemberDto> Members { get; set; } = new();

    // Number of members, so the client can show "3 / 5" and "Full".
    public int MemberCount => Members.Count;
}