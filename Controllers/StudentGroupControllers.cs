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
  [HttpGet]
  public IActionResult Create(int courseSessionId)
  {
    ViewBag.CourseSessionId = courseSessionId;
    return View();
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult Create(StudentGroup studentGroup)
  {
    if (!ModelState.IsValid)
    {
      return View(studentGroup);
    }

    _context.StudentGroups.Add(studentGroup);
    _context.SaveChanges();

    return RedirectToAction(nameof(Index),
     new { courseSessionId = studentGroup.CourseSessionId });
  }
  [HttpGet]
  public IActionResult Edit(int id)
  {
    var studentGroup = _context.StudentGroups.Find(id);

    if (studentGroup == null)
    {
      return NotFound();
    }
    return View(studentGroup);
  }
  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult Edit(StudentGroup studentGroup)
  {
    if (!ModelState.IsValid)
    {
      return View(studentGroup);
    }

    _context.StudentGroups.Update(studentGroup);
    _context.SaveChanges();

    return RedirectToAction(nameof(Index),
     new { courseSessionId = studentGroup.CourseSessionId });
  }
}