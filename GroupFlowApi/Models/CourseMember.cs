using System.ComponentModel.DataAnnotations;

namespace GroupFlowApi.Models;

public class CourseMember
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    public int CourseSessionId { get; set; }

    public CourseSession? CourseSession { get; set; }

    public List<GroupMembership> GroupMemberships { get; set; } = new();
}
