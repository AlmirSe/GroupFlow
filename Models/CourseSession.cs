using System.ComponentModel.DataAnnotations;

namespace GroupFlow.Models;

public class CourseSession
{
    public int Id { get; set; }

    public string? OwnerUserId { get; set; }

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters.")]
    public string CourseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Semester is required.")]
    [StringLength(50, ErrorMessage = "Semester cannot exceed 50 characters.")]
    public string Semester { get; set; } = string.Empty;

    public string JoinCode { get; set; } = string.Empty;

    public List<CourseMember> Members { get; set; } = new();

    public List<StudentGroup> Groups { get; set; } = new();
}
