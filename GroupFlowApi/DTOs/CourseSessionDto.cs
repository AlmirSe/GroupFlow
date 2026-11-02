
using System.ComponentModel.DataAnnotations;

namespace GroupFlowApi.DTOs;

public class CourseSessionDto
{
    public int Id { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public string JoinCode { get; set; } = string.Empty;
}

public class SaveCourseSessionDto
{
    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string CourseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Semester is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string Semester { get; set; } = string.Empty;
}
