
using System.Security.Cryptography;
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
public class CourseSessionsController : ControllerBase
{
    private readonly GroupFlowApiDbContext _context;
    private readonly ILogger<CourseSessionsController> _logger;

    public CourseSessionsController(
        GroupFlowApiDbContext context,
        ILogger<CourseSessionsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static CourseSessionDto ToDto(CourseSession course)
    {
        return new CourseSessionDto
        {
            Id = course.Id,
            CourseName = course.CourseName,
            Semester = course.Semester,
            JoinCode = course.JoinCode
        };
    }

    // GET: api/CourseSessions
    // All authenticated users can view courses.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseSessionDto>>> GetAll()
    {
        var courses = await _context.CourseSessions
            .AsNoTracking()
            .OrderBy(c => c.CourseName)
            .Select(c => new CourseSessionDto
            {
                Id = c.Id,
                CourseName = c.CourseName,
                Semester = c.Semester,
                JoinCode = c.JoinCode
            })
            .ToListAsync();

        return Ok(courses);
    }

    // GET: api/CourseSessions/1
    // All authenticated users can view a course.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseSessionDto>> GetById(int id)
    {
        var course = await _context.CourseSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound("Course not found.");
        }

        return Ok(ToDto(course));
    }

    // POST: api/CourseSessions
    // Only Admin can create courses.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseSessionDto>> Create(
        [FromBody] SaveCourseSessionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CourseName) ||
            string.IsNullOrWhiteSpace(dto.Semester))
        {
            return BadRequest("Course name and semester are required.");
        }

        // Generate a unique six-character join code.
        string joinCode;

        do
        {
            joinCode = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(3));
        }
        while (await _context.CourseSessions
            .AnyAsync(c => c.JoinCode == joinCode));

        var course = new CourseSession
        {
            CourseName = dto.CourseName.Trim(),
            Semester = dto.Semester.Trim(),
            JoinCode = joinCode
        };

        _context.CourseSessions.Add(course);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Course {CourseId} created.",
            course.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            ToDto(course));
    }

    // PUT: api/CourseSessions/1
    // Only Admin can update courses.
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SaveCourseSessionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CourseName) ||
            string.IsNullOrWhiteSpace(dto.Semester))
        {
            return BadRequest("Course name and semester are required.");
        }

        var course = await _context.CourseSessions.FindAsync(id);

        if (course == null)
        {
            return NotFound("Course not found.");
        }

        course.CourseName = dto.CourseName.Trim();
        course.Semester = dto.Semester.Trim();

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Course {CourseId} updated.",
            id);

        return NoContent();
    }

    // DELETE: api/CourseSessions/1
    // Only Admin can delete courses.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.CourseSessions.FindAsync(id);

        if (course == null)
        {
            return NotFound("Course not found.");
        }

        // Prevent deletion when groups or members belong to the course.
        bool hasGroups = await _context.StudentGroups
            .AnyAsync(g => g.CourseSessionId == id);

        bool hasMembers = await _context.CourseMembers
            .AnyAsync(m => m.CourseSessionId == id);

        if (hasGroups || hasMembers)
        {
            return Conflict(
                "Cannot delete a course containing groups or members.");
        }

        _context.CourseSessions.Remove(course);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Course {CourseId} deleted.",
            id);

        return NoContent();
    }
}

