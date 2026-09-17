namespace GroupFlow.Models;

public class CourseSession
{
    public int Id { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public string JoinCode { get; set; } = string.Empty;

    public List<CourseMember> Members { get; set; } = new();

    public List<StudentGroup> Groups { get; set; } = new();
}
