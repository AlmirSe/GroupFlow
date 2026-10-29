
using System.ComponentModel.DataAnnotations;

namespace GroupFlow.Models;

public class StudentGroup
{
    public int Id { get; set; }

    public string? OwnerUserId { get; set; }

    [Required(ErrorMessage = "Group name is required.")]
    [StringLength(100, ErrorMessage = "Group name cannot exceed 100 characters.")]
    public string GroupName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Project topic is required.")]
    [StringLength(200, ErrorMessage = "Project topic cannot exceed 200 characters.")]
    public string ProjectTopic { get; set; } = string.Empty;

    public int CourseSessionId { get; set; }

    public CourseSession? CourseSession { get; set; }

    public List<GroupMember> Members { get; set; } = new();

    public List<GroupMembership> GroupMemberships { get; set; } = new();
}
