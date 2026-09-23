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

    public StudentGroupsController(GroupFlowApiDbContext context)
    {
        _context = context;
    }

    // GET: api/StudentGroups
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentGroup>>> GetStudentGroups()
    {
        return await _context.StudentGroups.ToListAsync();
    }

    // GET: api/StudentGroups/5
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentGroup>> GetStudentGroup(int id)
    {
        var studentGroup = await _context.StudentGroups.FindAsync(id);

        if (studentGroup == null)
        {
            return NotFound();
        }

        return studentGroup;
    }
// POST: api/StudentGroups
    [HttpPost]
    public async Task<ActionResult<StudentGroup>> CreateStudentGroup(
        StudentGroup studentGroup)
    {
        _context.StudentGroups.Add(studentGroup);
        await _context.SaveChangesAsync();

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
            return BadRequest();
        }

        _context.Entry(studentGroup).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StudentGroupExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/StudentGroups/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudentGroup(int id)
    {
        var studentGroup = await _context.StudentGroups.FindAsync(id);

        if (studentGroup == null)
        {
            return NotFound();
        }

        _context.StudentGroups.Remove(studentGroup);
        await _context.SaveChangesAsync();

        return NoContent();
    }
 private bool StudentGroupExists(int id)
    {
        return _context.StudentGroups.Any(e => e.Id == id);
    }
}