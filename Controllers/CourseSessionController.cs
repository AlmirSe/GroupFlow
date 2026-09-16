using Microsoft.AspNetCore.Mvc;
using GroupFlow.Data;
using GroupFlow.Models;
using GroupFlow.Services;

namespace GroupFlow.Controllers;

public class CourseSessionController : Controller
{
    private readonly GroupFlowDbContext _context;

    public CourseSessionController(GroupFlowDbContext context)
    {
        _context = context;
    }

    // Viser alle course sessions
    public IActionResult Index()
    {
        var courseSessions = _context.CourseSessions.ToList();

        return View(courseSessions);
    }

    // Viser Create-skjemaet
    public IActionResult Create()
    {
        return View();
    }

    // Tar imot skjemaet og lagrer i databasen
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CourseSession courseSession)
    {
        if (ModelState.IsValid)
        {
            courseSession.JoinCode = JoinCodeGenerator.Generate();
            _context.CourseSessions.Add(courseSession);
            _context.SaveChanges();
            

            return RedirectToAction(nameof(Index));
        }

        return View(courseSession);
    }
}
