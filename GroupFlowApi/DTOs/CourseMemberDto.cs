
using System.ComponentModel.DataAnnotations;

namespace GroupFlowApi.DTOs;

public class CourseMemberDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int CourseSessionId { get; set; }
}

public class SaveCourseMemberDto
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Select a valid course.")]
    public int CourseSessionId { get; set; }
}
