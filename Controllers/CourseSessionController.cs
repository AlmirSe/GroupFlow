using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    // Viser alle kurs
    [HttpGet]
    public IActionResult Index()
    {
        var courseSessions = _context.CourseSessions.ToList();

        return View(courseSessions);
    }

    // Viser detaljsiden for ett kurs
    // og alle medlemmer som har joinet kurset
    [HttpGet]
    public IActionResult Details(int id)
    {
        var courseSession = _context.CourseSessions
            .Include(c => c.Members)
            .FirstOrDefault(c => c.Id == id);

        if (courseSession == null)
        {
            return NotFound();
        }

        return View(courseSession);
    }

    // Viser skjema for å opprette et nytt kurs
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Oppretter et nytt kurs
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CourseSession courseSession)
    {
        if (!ModelState.IsValid)
        {
            return View(courseSession);
        }

        // Genererer Join Code automatisk
        courseSession.JoinCode = JoinCodeGenerator.Generate();

        _context.CourseSessions.Add(courseSession);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // Viser siden der eleven skriver inn
    // navn, e-post og Join Code
    [HttpGet]
    public IActionResult Join()
    {
        return View();
    }

    // Kjøres når eleven trykker "Join Course"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Join(string name, string email, string joinCode)
    {
        // Sjekker at alle feltene er fylt ut
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(joinCode))
        {
            ViewBag.Error = "Please fill in all fields.";
            return View();
        }

        // Fjerner mellomrom og gjør Join Code uppercase
        joinCode = joinCode.Trim().ToUpper();

        // Finner kurset som har denne Join Code
        var courseSession = _context.CourseSessions
            .FirstOrDefault(c => c.JoinCode == joinCode);

        // Hvis Join Code ikke finnes
        if (courseSession == null)
        {
            ViewBag.Error = "Invalid join code.";
            return View();
        }

        // Lager nytt CourseMember
        var member = new CourseMember
        {
            Name = name.Trim(),
            Email = email.Trim(),
            CourseSessionId = courseSession.Id
        };

        // Lagrer medlemmet i databasen
        _context.CourseMembers.Add(member);
        _context.SaveChanges();

        // Sender eleven til detaljsiden for kurset
        return RedirectToAction(
            nameof(Details),
            new { id = courseSession.Id }
        );
    }
}
