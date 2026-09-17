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

    // Tar imot Create-skjemaet og lagrer i databasen
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CourseSession courseSession)
    {
        if (ModelState.IsValid)
        {
            // Genererer join code automatisk
            courseSession.JoinCode = JoinCodeGenerator.Generate();

            _context.CourseSessions.Add(courseSession);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        return View(courseSession);
    }

    // Viser siden hvor eleven skriver inn Join Code
    [HttpGet]
    public IActionResult Join()
    {
        return View();
    }

    // Tar imot Join Code fra eleven
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Join(string joinCode)
    {
        if (string.IsNullOrWhiteSpace(joinCode))
        {
            ViewBag.Error = "Please enter a join code.";
            return View();
        }

        // Gjør koden uppercase slik at f.eks. 9aupym også fungerer
        joinCode = joinCode.Trim().ToUpper();

        // Finner kurset med denne koden
        var courseSession = _context.CourseSessions
            .FirstOrDefault(c => c.JoinCode == joinCode);

        if (courseSession == null)
        {
            ViewBag.Error = "Invalid join code.";
            return View();
        }

        // Foreløpig sender vi eleven tilbake til oversikten.
        // Senere kan vi registrere eleven i kurset her.
        return RedirectToAction(nameof(Index));
    }
}
