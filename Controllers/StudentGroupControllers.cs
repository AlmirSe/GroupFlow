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
// --------------------------------------------------
    // EDIT - POST
    // Lagrer endringer på gruppen
    // --------------------------------------------------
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

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId = studentGroup.CourseSessionId
            }
        );
    }


    // --------------------------------------------------
    // DELETE - POST
    // Sletter en gruppe og medlemmene i gruppen
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var studentGroup = _context.StudentGroups
            .Include(g => g.Members)
            .FirstOrDefault(g => g.Id == id);

        if (studentGroup == null)
        {
            return NotFound();
        }

        // Vi trenger CourseSessionId etter at gruppen er slettet,
        // slik at brukeren kan sendes tilbake til riktig kurs.
        int courseSessionId =
            studentGroup.CourseSessionId;

        // Slett gruppemedlemmene først.
        if (studentGroup.Members != null &&
            studentGroup.Members.Any())
        {
            _context.GroupMembers.RemoveRange(
                studentGroup.Members
            );
        }

        // Slett selve gruppen.
        _context.StudentGroups.Remove(
            studentGroup
        );

        _context.SaveChanges();

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId = courseSessionId
            }
        );
    }


    // --------------------------------------------------
    // JOIN GROUP - POST
    // Legger innlogget/studenten som medlem i gruppen
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult JoinGroup(int groupId)
    {
        var courseMemberId =
            HttpContext.Session.GetInt32("CourseMemberId");

        if (courseMemberId == null)
        {
            return RedirectToAction(
                "Join",
                "CourseSession"
            );
        }

        var courseMember =
            _context.CourseMembers.Find(
                courseMemberId.Value
            );

        var group =
            _context.StudentGroups.Find(groupId);

        if (courseMember == null ||
            group == null)
        {
            return NotFound();
        }

        var alreadyInGroup =
            _context.GroupMembers.Any(m =>
                m.StudentGroupId == groupId &&
                m.Email.ToLower() ==
                courseMember.Email.ToLower()
            );

        if (alreadyInGroup)
        {
            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        group.CourseSessionId
                }
            );
        }
 var groupMember = new GroupMember
        {
            Name = courseMember.Name,
            Email = courseMember.Email,
            StudentGroupId = group.Id
        };

        _context.GroupMembers.Add(groupMember);
        _context.SaveChanges();

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId =
                    group.CourseSessionId
            }
        );
    }


    // --------------------------------------------------
    // LEAVE GROUP - POST
    // Fjerner studenten fra gruppen
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult LeaveGroup(int groupId)
    {
        var courseMemberId =
            HttpContext.Session.GetInt32("CourseMemberId");

        if (courseMemberId == null)
        {
            return RedirectToAction(
                "Join",
                "CourseSession"
            );
        }

        var courseMember =
            _context.CourseMembers.Find(
                courseMemberId.Value
            );

        var group =
            _context.StudentGroups.Find(groupId);

        if (courseMember == null ||
            group == null)
        {
            return NotFound();
        }

        var groupMember =
            _context.GroupMembers.FirstOrDefault(m =>
                m.StudentGroupId == groupId &&
                m.Email.ToLower() ==
                courseMember.Email.ToLower()
            );

        if (groupMember != null)
        {
            _context.GroupMembers.Remove(
                groupMember
            );

            _context.SaveChanges();
        }

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId =
                    group.CourseSessionId
            }
        );
    }
}
