using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroupFlowApi.Data;
using GroupFlowApi.Models;

namespace GroupFlowApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentGroupsController : ControllerBase
{
    private readonly GroupFlowApiDbContext _context;
    private readonly ILogger<StudentGroupsController> _logger;

    public StudentGroupsController(
        GroupFlowApiDbContext context,
        ILogger<StudentGroupsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/StudentGroups
    // Filter by course, group name and project topic.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentGroup>>> GetStudentGroups(
        [FromQuery] int? courseSessionId,
        [FromQuery] string? groupName,
        [FromQuery] string? projectTopic)
    {
        var query = _context.StudentGroups.AsNoTracking().AsQueryable();

        if (courseSessionId.HasValue)
        {
            query = query.Where(g =>
                g.CourseSessionId == courseSessionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(groupName))
        {
            query = query.Where(g =>
                g.GroupName.Contains(groupName));
        }

        if (!string.IsNullOrWhiteSpace(projectTopic))
        {
            query = query.Where(g =>
                g.ProjectTopic.Contains(projectTopic));
        }

        return await query.ToListAsync();
    }

    // GET: api/StudentGroups/5
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentGroup>> GetStudentGroup(int id)
    {
        var group = await _context.StudentGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group == null)
        {
            return NotFound();
        }

        return group;
    }

    // POST: api/StudentGroups
    [HttpPost]
    public async Task<ActionResult<StudentGroup>> CreateStudentGroup(
        StudentGroup studentGroup)
    {
        if (!await _context.CourseSessions.AnyAsync(
            c => c.Id == studentGroup.CourseSessionId))
        {
            return BadRequest("The selected course does not exist.");
        }

        _context.StudentGroups.Add(studentGroup);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Student group {GroupId} created.",
            studentGroup.Id);

        return CreatedAtAction(
            nameof(GetStudentGroup),
            new { id = studentGroup.Id },
            studentGroup);
    }

    // PUT: api/StudentGroups/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudentGroup(
        int id,
        StudentGroup studentGroup)
    {
        if (id != studentGroup.Id)
        {
            return BadRequest("Group ID does not match.");
        }

        var existingGroup = await _context.StudentGroups.FindAsync(id);

        if (existingGroup == null)
        {
            return NotFound();
        }

        // Prevent moving groups between courses.
        if (existingGroup.CourseSessionId != studentGroup.CourseSessionId)
        {
            return BadRequest(
                "A group cannot be moved to another course.");
        }

        existingGroup.GroupName = studentGroup.GroupName;
        existingGroup.ProjectTopic = studentGroup.ProjectTopic;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/StudentGroups/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudentGroup(int id)
    {
        var group = await _context.StudentGroups.FindAsync(id);

        if (group == null)
        {
            return NotFound();
        }

        _context.StudentGroups.Remove(group);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/StudentGroups/5/join
    [HttpPost("{groupId}/join")]
    public async Task<IActionResult> JoinGroup(
        int groupId,
        [FromBody] JoinGroupRequest request)
    {
        var group = await _context.StudentGroups.FindAsync(groupId);

        if (group == null)
        {
            return NotFound("Group not found.");
        }

        var member = await _context.CourseMembers
            .FindAsync(request.CourseMemberId);

        if (member == null)
        {
            return NotFound("Course member not found.");
        }

        if (member.CourseSessionId != group.CourseSessionId)
        {
            return BadRequest(
                "The student does not belong to this course.");
        }

        var alreadyInGroup = await _context.GroupMemberships
            .AnyAsync(m =>
                m.CourseMemberId == member.Id &&
                m.StudentGroupId == groupId);

        if (alreadyInGroup)
        {
            return BadRequest(
                "The student is already a member of this group.");
        }

        var alreadyInAnotherGroup = await _context.GroupMemberships
            .AnyAsync(m =>
                m.CourseMemberId == member.Id &&
                m.StudentGroup != null &&
                m.StudentGroup.CourseSessionId == group.CourseSessionId);

        if (alreadyInAnotherGroup)
        {
            return BadRequest(
                "A student can only join one group per course.");
        }

        var memberCount = await _context.GroupMemberships
            .CountAsync(m => m.StudentGroupId == groupId);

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

        _context.GroupMemberships.Add(membership);
        await _context.SaveChangesAsync();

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
        var membership = await _context.GroupMemberships
            .FirstOrDefaultAsync(m =>
                m.StudentGroupId == groupId &&
                m.CourseMemberId == courseMemberId);

        if (membership == null)
        {
            return NotFound("Group membership not found.");
        }

        _context.GroupMemberships.Remove(membership);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class JoinGroupRequest
{
    public int CourseMemberId { get; set; }
}
