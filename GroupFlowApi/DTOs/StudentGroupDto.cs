namespace GroupFlowApi.DTOs;

public class StudentGroupDto
{
    public int Id { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public string ProjectTopic { get; set; } = string.Empty;

    public int CourseSessionId { get; set; }
}