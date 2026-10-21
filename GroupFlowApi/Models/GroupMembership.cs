namespace GroupFlowApi.Models;

public class GroupMembership
{
    public int Id { get; set; }

    public int CourseMemberId { get; set; }
    public CourseMember? CourseMember { get; set; }

    public int StudentGroupId { get; set; }
    public StudentGroup? StudentGroup { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
