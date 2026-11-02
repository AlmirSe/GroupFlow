
using GroupFlowApi.Data;
using GroupFlowApi.DTOs;
using GroupFlowApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroupFlowApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CourseMembersController : ControllerBase
{
    private readonly GroupFlowApiDbContext _context;
    private readonly ILogger<CourseMembersController> _logger;

    public CourseMembersController(
        GroupFlowApiDbContext context,
        ILogger<CourseMembersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static CourseMemberDto ToDto(CourseMember member)
    {
        return new CourseMemberDto
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            CourseSessionId = member.CourseSessionId
        };
    }

    // GET: api/CourseMembers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseMemberDto>>> GetAll(
        [FromQuery] int? courseSessionId,
        [FromQuery] string? name)
    {
        var query = _context.CourseMembers
            .AsNoTracking()
            .AsQueryable();

        if (courseSessionId.HasValue)
        {
            query = query.Where(
                m => m.CourseSessionId == courseSessionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(
                m => m.Name.Contains(name.Trim()));
        }

        var members = await query
            .OrderBy(m => m.Name)
            .ToListAsync();

        return Ok(members.Select(ToDto).ToList());
    }

    // GET: api/CourseMembers/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseMemberDto>> GetById(int id)
    {
        var member = await _context.CourseMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null)
        {
            return NotFound("Course member not found.");
        }

        return Ok(ToDto(member));
    }

    // POST: api/CourseMembers
    [HttpPost]
    public async Task<ActionResult<CourseMemberDto>> Create(
        [FromBody] SaveCourseMemberDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) ||
            string.IsNullOrWhiteSpace(dto.Email))
        {
            return BadRequest("Name and email are required.");
        }

        bool courseExists = await _context.CourseSessions
            .AnyAsync(c => c.Id == dto.CourseSessionId);

        if (!courseExists)
        {
            return BadRequest("Course does not exist.");
        }

        bool emailExists = await _context.CourseMembers
            .AnyAsync(m =>
                m.CourseSessionId == dto.CourseSessionId &&
                m.Email.ToLower() == dto.Email.Trim().ToLower());

        if (emailExists)
        {
            return Conflict(
                "A member with this email already exists in this course.");
        }

        var member = new CourseMember
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            CourseSessionId = dto.CourseSessionId
        };

        _context.CourseMembers.Add(member);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Course member {MemberId} created in course {CourseId}.",
            member.Id,
            member.CourseSessionId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = member.Id },
            ToDto(member));
    }

    // PUT: api/CourseMembers/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SaveCourseMemberDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) ||
            string.IsNullOrWhiteSpace(dto.Email))
        {
            return BadRequest("Name and email are required.");
        }

        var existing = await _context.CourseMembers
            .FirstOrDefaultAsync(m => m.Id == id);

        if (existing == null)
        {
            return NotFound("Course member not found.");
        }

        bool courseExists = await _context.CourseSessions
            .AnyAsync(c => c.Id == dto.CourseSessionId);

        if (!courseExists)
        {
            return BadRequest("Course does not exist.");
        }

        // Do not move members who already belong to a group.
        if (existing.CourseSessionId != dto.CourseSessionId)
        {
            bool hasMembership = await _context.GroupMemberships
                .AnyAsync(m => m.CourseMemberId == id);

            if (hasMembership)
            {
                return Conflict(
                    "A member must leave their group before changing courses.");
            }
        }

        bool emailExists = await _context.CourseMembers
            .AnyAsync(m =>
                m.Id != id &&
                m.CourseSessionId == dto.CourseSessionId &&
                m.Email.ToLower() == dto.Email.Trim().ToLower());

        if (emailExists)
        {
            return Conflict(
                "A member with this email already exists in this course.");
        }

        existing.Name = dto.Name.Trim();
        existing.Email = dto.Email.Trim();
        existing.CourseSessionId = dto.CourseSessionId;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Course member {MemberId} updated.",
            id);

        return NoContent();
    }

    // DELETE: api/CourseMembers/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await _context.CourseMembers
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null)
        {
            return NotFound("Course member not found.");
        }

        bool hasMembership = await _context.GroupMemberships
            .AnyAsync(m => m.CourseMemberId == id);

        if (hasMembership)
        {
            return Conflict(
                "A member must leave their group before being deleted.");
        }

        _context.CourseMembers.Remove(member);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Course member {MemberId} deleted.",
            id);

        return NoContent();
    }
}

