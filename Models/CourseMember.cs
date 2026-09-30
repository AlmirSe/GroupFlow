namespace GroupFlow.Models;

public class CourseMember
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int CourseSessionId { get; set; }

    public CourseSession? CourseSession { get; set; }

    public List<GroupMembership> GroupMemberships { get; set; } = new();
}
