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

    // Viser alle course sessions
    public IActionResult Index()
    {
        var courseSessions = _context.CourseSessions.ToList();

        return View(courseSessions);
    }

    // Viser detaljer om ett kurs og medlemmene i kurset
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

    // Viser Create-skjemaet
    [HttpGet]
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
            // Genererer Join Code automatisk
            courseSession.JoinCode = JoinCodeGenerator.Generate();

            _context.CourseSessions.Add(courseSession);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        return View(courseSession);
    }

    // Viser siden hvor eleven kan bli med i et kurs
    [HttpGet]
    public IActionResult Join()
    {
        return View();
    }

    // Tar imot navn, e-post og Join Code fra eleven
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

        // Gjør Join Code uppercase slik at f.eks. 9aupym også fungerer
        joinCode = joinCode.Trim().ToUpper();

        // Finner kurset som har denne Join Code
        var courseSession = _context.CourseSessions
            .FirstOrDefault(c => c.JoinCode == joinCode);

        if (courseSession == null)
        {
            ViewBag.Error = "Invalid join code.";
            return View();
        }

        // Oppretter medlemmet
        var courseMember = new CourseMember
        {
            Name = name.Trim(),
            Email = email.Trim(),
            CourseSessionId = courseSession.Id
        };

        // Lagrer medlemmet i databasen
        _context.CourseMembers.Add(courseMember);
        _context.SaveChanges();

        // Sender brukeren til detaljsiden for kurset
        return RedirectToAction(nameof(Details), new { id = courseSession.Id });
    }
}
