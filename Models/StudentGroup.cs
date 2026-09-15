namespace GroupFlow.Models;

public class StudentGroup
{
    public int Id {get; set;}
    public string GroupName {get; set;} = string.Empty;

    public string ProjectTopic {get; set;} = string.Empty;
    public int CourseSessionId {get; set;}
    public CourseSession? CourseSession {get; set;} 
    public List<GroupMember> Members {get; set;} = new();
}