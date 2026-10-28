using System.ComponentModel.DataAnnotations;

namespace GroupFlowApi.DTOs;

public class SaveStudentGroupDto
{
    [Required(ErrorMessage = "Group name is required.")]
    [StringLength(100)]
    public string GroupName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Project topic is required.")]
    [StringLength(200)]
    public string ProjectTopic { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "A valid course is required.")]
    public int CourseSessionId { get; set; }
}
