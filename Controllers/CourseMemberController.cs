using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using GroupFlow.Data;
using GroupFlow.Models;

namespace GroupFlow.Controllers;

[Authorize]
public class CourseMemberController : Controller
{
    private readonly GroupFlowDbContext _context;

    public CourseMemberController(GroupFlowDbContext context)
    {
        _context = context;
    }

    // READ - viser alle kursmedlemmer
    public IActionResult Index()
    {
        var members = _context.CourseMembers
            .Include(m => m.CourseSession)
            .ToList();

        return View(members);
    }

    // CREATE - GET
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.CourseSessions = _context.CourseSessions.ToList();
        return View();
    }

    // CREATE - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CourseMember member)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CourseSessions = _context.CourseSessions.ToList();
            return View(member);
        }

        _context.CourseMembers.Add(member);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // EDIT - GET
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var member = _context.CourseMembers.Find(id);

        if (member == null)
        {
            return NotFound();
        }

        ViewBag.CourseSessions = _context.CourseSessions.ToList();

        return View(member);
    }

    // EDIT - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, CourseMember member)
    {
        if (id != member.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.CourseSessions = _context.CourseSessions.ToList();
            return View(member);
        }

        var existingMember = _context.CourseMembers.Find(id);

        if (existingMember == null)
        {
            return NotFound();
        }

        existingMember.Name = member.Name;
        existingMember.Email = member.Email;
        existingMember.CourseSessionId = member.CourseSessionId;

        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // DELETE - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var member = _context.CourseMembers.Find(id);

        if (member == null)
        {
            return NotFound();
        }

        _context.CourseMembers.Remove(member);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}
