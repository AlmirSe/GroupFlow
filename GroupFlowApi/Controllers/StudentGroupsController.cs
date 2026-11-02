
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GroupFlowApi.DTOs;
using GroupFlowApi.Models;
using GroupFlowApi.Repositories;

namespace GroupFlowApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StudentGroupsController : ControllerBase
{
    private readonly IStudentGroupRepository _repository;
    private readonly ILogger<StudentGroupsController> _logger;

    public StudentGroupsController(
        IStudentGroupRepository repository,
        ILogger<StudentGroupsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    private static StudentGroupDto ToDto(StudentGroup group)
    {
        return new StudentGroupDto
        {
            Id = group.Id,
            GroupName = group.GroupName,
            ProjectTopic = group.ProjectTopic,
            CourseSessionId = group.CourseSessionId,
            Members = group.GroupMemberships
                .Where(m => m.CourseMember != null)
                .Select(m => new GroupMemberDto
                {
                    Id = m.CourseMember!.Id,
                    Name = m.CourseMember.Name,
                    Email = m.CourseMember.Email
                })
                .ToList()
        };
    }

    // GET: api/StudentGroups
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentGroupDto>>> GetStudentGroups(
        [FromQuery] int? courseSessionId,
        [FromQuery] string? groupName,
        [FromQuery] string? projectTopic)
    {
        var groups = await _repository.GetAllAsync(
            courseSessionId,
            groupName,
            projectTopic);

        return Ok(groups.Select(ToDto).ToList());
    }

    // GET: api/StudentGroups/5
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentGroupDto>> GetStudentGroup(int id)
    {
        var group = await _repository.GetByIdAsync(id);

        if (group == null)
        {
            return NotFound("Group not found.");
        }

        return Ok(ToDto(group));
    }

    // POST: api/StudentGroups
    [HttpPost]
    public async Task<ActionResult<StudentGroupDto>> CreateStudentGroup(
        [FromBody] SaveStudentGroupDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!await _repository.CourseExistsAsync(dto.CourseSessionId))
        {
            return BadRequest("The selected course does not exist.");
        }

        var group = new StudentGroup
        {
            GroupName = dto.GroupName,
            ProjectTopic = dto.ProjectTopic,
            CourseSessionId = dto.CourseSessionId
        };

        await _repository.AddAsync(group);

        _logger.LogInformation(
            "Student group {GroupId} created.",
            group.Id);

        return CreatedAtAction(
            nameof(GetStudentGroup),
            new { id = group.Id },
            ToDto(group));
    }

    // PUT: api/StudentGroups/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudentGroup(
        int id,
        [FromBody] SaveStudentGroupDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var existingGroup = await _repository.GetByIdAsync(id);

        if (existingGroup == null)
        {
            return NotFound("Group not found.");
        }

        if (existingGroup.CourseSessionId != dto.CourseSessionId)
        {
            return BadRequest(
                "A group cannot be moved to another course.");
        }

        existingGroup.GroupName = dto.GroupName;
        existingGroup.ProjectTopic = dto.ProjectTopic;

        await _repository.SaveChangesAsync();

        _logger.LogInformation(
            "Student group {GroupId} updated.",
            id);

        return NoContent();
    }

    // DELETE: api/StudentGroups/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudentGroup(int id)
    {
        var group = await _repository.GetByIdAsync(id);

        if (group == null)
        {
            return NotFound("Group not found.");
        }

        await _repository.DeleteAsync(group);

        _logger.LogInformation(
            "Student group {GroupId} deleted.",
            id);

        return NoContent();
    }

    // POST: api/StudentGroups/5/join
    [HttpPost("{groupId}/join")]
    public async Task<IActionResult> JoinGroup(
        int groupId,
        [FromBody] JoinGroupRequest request)
    {
        if (request.CourseMemberId <= 0)
        {
            return BadRequest("A valid course member ID is required.");
        }

        var group = await _repository.GetByIdAsync(groupId);

        if (group == null)
        {
            return NotFound("Group not found.");
        }

        var member = await _repository.GetCourseMemberAsync(
            request.CourseMemberId);

        if (member == null)
        {
            return NotFound("Course member not found.");
        }

        if (member.CourseSessionId != group.CourseSessionId)
        {
            return BadRequest(
                "The student does not belong to this course.");
        }

        if (await _repository.IsMemberOfGroupAsync(
            member.Id,
            groupId))
        {
            return BadRequest(
                "The student is already a member of this group.");
        }

        if (await _repository.IsMemberOfAnotherGroupInCourseAsync(
            member.Id,
            group.CourseSessionId))
        {
            return BadRequest(
                "A student can only join one group per course.");
        }

        var memberCount = await _repository.GetMemberCountAsync(groupId);

        if (memberCount >= 5)
        {
            return BadRequest(
                "This group is full. Maximum 5 members.");
        }

        var membership = new GroupMembership
        {
            CourseMemberId = member.Id,
            StudentGroupId = groupId
        };

        await _repository.AddMembershipAsync(membership);

        _logger.LogInformation(
            "Member {MemberId} joined group {GroupId}.",
            member.Id,
            groupId);

        return Ok(new
        {
            message = "Student joined the group successfully."
        });
    }

    // DELETE: api/StudentGroups/5/leave/3
    [HttpDelete("{groupId}/leave/{courseMemberId}")]
    public async Task<IActionResult> LeaveGroup(
        int groupId,
        int courseMemberId)
    {
        var membership = await _repository.GetMembershipAsync(
            groupId,
            courseMemberId);

        if (membership == null)
        {
            return NotFound("Group membership not found.");
        }

        await _repository.RemoveMembershipAsync(membership);

        _logger.LogInformation(
            "Member {MemberId} left group {GroupId}.",
            courseMemberId,
            groupId);

        return NoContent();
    }
}

public class JoinGroupRequest
{
    public int CourseMemberId { get; set; }
}

