using System.ComponentModel.DataAnnotations;

namespace GroupFlow.Models;

public class CourseMember
{
    public int Id { get; set; }

    public string? UserId { get; set;} 

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
    public int CourseSessionId { get; set; }

    public CourseSession? CourseSession { get; set; }

    public List<GroupMembership> GroupMemberships { get; set; } = new();
}
