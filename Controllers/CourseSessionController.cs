using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using GroupFlow.Data;
using GroupFlow.Models;
using GroupFlow.Services;
using System.Security.Claims;

namespace GroupFlow.Controllers;

[Authorize]
public class CourseSessionController : Controller
{
    private readonly GroupFlowDbContext _context;

    public CourseSessionController(GroupFlowDbContext context)
    {
        _context = context;
    }

    // --------------------------------------------------
    // INDEX
    // Viser alle kurs
    // --------------------------------------------------
    public IActionResult Index()
    {
        var courseSessions = _context.CourseSessions.ToList();

        return View(courseSessions);
    }


    // --------------------------------------------------
    // MY COURSES
    // Viser kursene studenten har blitt med i
    // --------------------------------------------------
    
[HttpGet]
public IActionResult MyCourses()
{
    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var courses = _context.CourseSessions
        .Where(c => c.Members.Any(m => m.UserId == currentUserId))
        .ToList();

    return View(courses);
}


    // --------------------------------------------------
    // CREATE - GET
    // Viser siden for å opprette et nytt kurs
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }


    // --------------------------------------------------
    // CREATE - POST
    // Oppretter et nytt kurs
    // --------------------------------------------------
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
        courseSession.OwnerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        _context.CourseSessions.Add(courseSession);
        _context.SaveChanges();

        // Automatically add the course creator as a member.

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = _context.Users.FirstOrDefault(u => u.Id == currentUserId);

        if (user != null)
        {
            var member = new CourseMember
            {
                Name = user.UserName ?? "Course Owner",
                Email = user.Email ?? "",
                CourseSessionId = courseSession.Id,
                UserId = currentUserId
            };

            _context.CourseMembers.Add(member);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }


    // --------------------------------------------------
    // JOIN - GET
    // Viser siden der studenten skriver inn
    // navn, e-post og Join Code
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Join()
    {
        return View();
    }


    // --------------------------------------------------
    // JOIN - POST
    // Registrerer studenten i kurset
    // --------------------------------------------------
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

        // Rydder opp input
        name = name.Trim();
        email = email.Trim().ToLower();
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

        // Sjekker om denne e-posten allerede
        // er registrert i dette kurset
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        bool alreadyMember = _context.CourseMembers.Any(m =>
            m.CourseSessionId == courseSession.Id &&
            m.UserId == currentUserId);

        if (alreadyMember)
        {
            ViewBag.Error = "This email has already joined this course.";
            return View();
        }

        // Oppretter nytt medlem
        var member = new CourseMember
        {
            Name = name,
            Email = email,
            CourseSessionId = courseSession.Id,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
        };

        // Lagrer medlemmet i databasen
        _context.CourseMembers.Add(member);
        _context.SaveChanges();


        // Sender studenten til My Courses
        return RedirectToAction(nameof(MyCourses));
    }


    // --------------------------------------------------
    // DETAILS
    // Viser informasjon om ett kurs
    // og alle medlemmene i kurset
    // --------------------------------------------------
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


    // --------------------------------------------------
    // EDIT - GET
    // Viser skjema for å redigere et kurs
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var courseSession = _context.CourseSessions.Find(id);

        if (courseSession == null)
        {
            return NotFound();
        }

        if (courseSession.OwnerUserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Forbid();
        }

        return View(courseSession);
    }


    // --------------------------------------------------
    // EDIT - POST
    // Lagrer endringer i kurset
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, CourseSession courseSession)
    {
        if (id != courseSession.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(courseSession);
        }

        var existingCourse = _context.CourseSessions.Find(id);

        if (existingCourse == null)
        {
            return NotFound();
        }
        
        if (existingCourse.OwnerUserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Forbid();
        }

        // Oppdaterer bare feltene som skal kunne redigeres.
        // JoinCode beholdes uendret.
        existingCourse.CourseName = courseSession.CourseName;
        existingCourse.Semester = courseSession.Semester;

        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }


    // --------------------------------------------------
    // DELETE - POST
    // Sletter et kurs
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var courseSession = _context.CourseSessions
            .Include(c => c.Members)
            .Include(c => c.Groups)
            .FirstOrDefault(c => c.Id == id);

        if (courseSession == null)
        {
            return NotFound();
        }
        
        if (courseSession.OwnerUserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Forbid();
        }

        _context.CourseSessions.Remove(courseSession);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}
