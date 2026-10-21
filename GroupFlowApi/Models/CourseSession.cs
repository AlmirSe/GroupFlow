using System.ComponentModel.DataAnnotations;

namespace GroupFlowApi.Models;

public class CourseSession
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100)]
    public string CourseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Semester is required.")]
    [StringLength(50)]
    public string Semester { get; set; } = string.Empty;

    public string JoinCode { get; set; } = string.Empty;

    public List<CourseMember> Members { get; set; } = new();

    public List<StudentGroup> Groups { get; set; } = new();
}
