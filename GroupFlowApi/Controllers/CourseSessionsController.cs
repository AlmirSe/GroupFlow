using GroupFlowApi.Data;
using GroupFlowApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroupFlowApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseSessionsController : ControllerBase
{
    private readonly GroupFlowApiDbContext _context;

    public CourseSessionsController(GroupFlowApiDbContext context)
    {
        _context = context;
    }

    // GET: api/CourseSessions
    [HttpGet]
    public async Task<ActionResult<List<CourseSession>>> GetAll()
    {
        return await _context.CourseSessions
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/CourseSessions/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseSession>> GetById(int id)
    {
        var course = await _context.CourseSessions.FindAsync(id);

        if (course == null)
            return NotFound();

        return Ok(course);
    }

    // POST: api/CourseSessions
    [HttpPost]
    public async Task<ActionResult<CourseSession>> Create(
        CourseSession course)
    {
        course.Id = 0;
        course.JoinCode = Guid.NewGuid()
            .ToString("N")[..6]
            .ToUpperInvariant();

        _context.CourseSessions.Add(course);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            course);
    }

    // PUT: api/CourseSessions/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CourseSession course)
    {
        if (id != course.Id)
            return BadRequest("Course ID does not match.");

        var existing = await _context.CourseSessions.FindAsync(id);

        if (existing == null)
            return NotFound();

        existing.CourseName = course.CourseName;
        existing.Semester = course.Semester;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/CourseSessions/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.CourseSessions.FindAsync(id);

        if (course == null)
            return NotFound();

        _context.CourseSessions.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
