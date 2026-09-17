using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroupFlow.Data;
using GroupFlow.Models;

namespace GroupFlow.Controllers;

public class StudentGroupController : Controller
{
  private readonly GroupFlowDbContext _context;
  public StudentGroupController(GroupFlowDbContext context)
  {
    _context = context;
  }

  public IActionResult Index(int courseSessionId)
  {
    var groups = _context.StudentGroups
    .Include(g => g.Members)
    .Where(g => g.CourseSessionId == courseSessionId)
    .ToList();

    ViewBag.CourseSessionId = courseSessionId;
    return View(groups);
  }
}