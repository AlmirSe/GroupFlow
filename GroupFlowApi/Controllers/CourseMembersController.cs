using GroupFlowApi.Data;
using GroupFlowApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroupFlowApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseMembersController : ControllerBase
{
    private readonly GroupFlowApiDbContext _context;

    public CourseMembersController(GroupFlowApiDbContext context)
    {
        _context = context;
    }

    // GET: api/CourseMembers
    [HttpGet]
    public async Task<ActionResult<List<CourseMember>>> GetAll()
    {
        return await _context.CourseMembers
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/CourseMembers/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseMember>> GetById(int id)
    {
        var member = await _context.CourseMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null)
            return NotFound();

        return Ok(member);
    }

    // POST: api/CourseMembers
    [HttpPost]
    public async Task<ActionResult<CourseMember>> Create(
        CourseMember member)
    {
        var courseExists = await _context.CourseSessions
            .AnyAsync(c => c.Id == member.CourseSessionId);

        if (!courseExists)
            return BadRequest("Course does not exist.");

        member.Id = 0;

        _context.CourseMembers.Add(member);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = member.Id },
            member);
    }

    // PUT: api/CourseMembers/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CourseMember member)
    {
        if (id != member.Id)
            return BadRequest("Member ID does not match.");

        var existing = await _context.CourseMembers.FindAsync(id);

        if (existing == null)
            return NotFound();

        var courseExists = await _context.CourseSessions
            .AnyAsync(c => c.Id == member.CourseSessionId);

        if (!courseExists)
            return BadRequest("Course does not exist.");

        existing.Name = member.Name;
        existing.Email = member.Email;
        existing.CourseSessionId = member.CourseSessionId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/CourseMembers/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await _context.CourseMembers.FindAsync(id);

        if (member == null)
            return NotFound();

        _context.CourseMembers.Remove(member);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
