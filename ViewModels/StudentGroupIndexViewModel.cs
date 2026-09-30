using GroupFlow.Models;

namespace GroupFlow.ViewModels;

public class StudentGroupIndexViewModel
{
    public int CourseSessionId { get; set; }

    public List<StudentGroup> Groups { get; set; } = new();

    public int? CurrentCourseMemberId { get; set; }

    public string? CurrentMemberEmail { get; set; }

    // Search/filter parameters
    public string? GroupNameSearch { get; set; }

    public string? ProjectTopicSearch { get; set; }
}
