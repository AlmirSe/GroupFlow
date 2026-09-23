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


    // --------------------------------------------------
    // INDEX
    // Viser alle grupper for et bestemt kurs
    // --------------------------------------------------
    public IActionResult Index(int courseSessionId)
    {
        Console.WriteLine($"CURRENT COURSE ID: {courseSessionId}");

        var groups = _context.StudentGroups
            .Include(g => g.Members)
            .Where(g => g.CourseSessionId == courseSessionId)
            .ToList();

        ViewBag.CourseSessionId = courseSessionId;

        var courseMemberId =
            HttpContext.Session.GetInt32("CourseMemberId");

        if (courseMemberId != null)
        {
            var currentMember =
                _context.CourseMembers.Find(courseMemberId.Value);

            ViewBag.CurrentMemberEmail = currentMember?.Email;
        }

        return View(groups);
    }
// --------------------------------------------------
    // CREATE - GET
    // Viser skjema for å opprette en ny gruppe
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Create(int courseSessionId)
    {
        ViewBag.CourseSessionId = courseSessionId;

        return View();
    }


    // --------------------------------------------------
    // CREATE - POST
    // Oppretter en ny studentgruppe
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentGroup studentGroup)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CourseSessionId = studentGroup.CourseSessionId;

            return View(studentGroup);
        }

        _context.StudentGroups.Add(studentGroup);
        _context.SaveChanges();

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId = studentGroup.CourseSessionId
            }
        );
    }


    // --------------------------------------------------
    // EDIT - GET
    // Henter gruppen som skal redigeres
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var studentGroup =
            _context.StudentGroups.Find(id);

        if (studentGroup == null)
        {
            return NotFound();
        }

        return View(studentGroup);
    }

