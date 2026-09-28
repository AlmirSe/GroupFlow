using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroupFlow.Data;
using GroupFlow.Models;

namespace GroupFlow.Controllers;

public class StudentGroupController : Controller
{
    private readonly GroupFlowDbContext _context;
    private readonly ILogger<StudentGroupController> _logger;

    public StudentGroupController(
        GroupFlowDbContext context,
        ILogger<StudentGroupController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // --------------------------------------------------
    // INDEX
    // Displays all groups for a specific course
    // --------------------------------------------------
    public IActionResult Index(int courseSessionId)
    {
        _logger.LogInformation(
            "Loading student groups for course {CourseSessionId}",
            courseSessionId);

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
    // Displays the form for creating a student group
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Create(int courseSessionId)
    {
        ViewBag.CourseSessionId = courseSessionId;

        return View();
    }

    // --------------------------------------------------
    // CREATE - POST
    // Creates a new student group
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentGroup studentGroup)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CourseSessionId =
                studentGroup.CourseSessionId;

            _logger.LogWarning(
                "Invalid data when creating a student group.");

            return View(studentGroup);
        }

        try
        {
            _context.StudentGroups.Add(studentGroup);
            _context.SaveChanges();

            _logger.LogInformation(
                "Student group {GroupId} was created.",
                studentGroup.Id);

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        studentGroup.CourseSessionId
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while creating a student group.");

            ModelState.AddModelError(
                "",
                "Unable to create the group. Please try again.");

            ViewBag.CourseSessionId =
                studentGroup.CourseSessionId;

            return View(studentGroup);
        }
    }

    // --------------------------------------------------
    // EDIT - GET
    // Retrieves the group that will be edited
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var studentGroup =
            _context.StudentGroups.Find(id);

        if (studentGroup == null)
        {
            _logger.LogWarning(
                "Student group {GroupId} was not found.",
                id);

            return NotFound();
        }

        return View(studentGroup);
    }

    // --------------------------------------------------
    // EDIT - POST
    // Saves changes to a student group
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(StudentGroup studentGroup)
    {
        if (!ModelState.IsValid)
        {
            return View(studentGroup);
        }

        try
        {
            _context.StudentGroups.Update(studentGroup);
            _context.SaveChanges();

            _logger.LogInformation(
                "Student group {GroupId} was updated.",
                studentGroup.Id);

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        studentGroup.CourseSessionId
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while updating student group {GroupId}.",
                studentGroup.Id);

            ModelState.AddModelError(
                "",
                "Unable to update the group. Please try again.");

            return View(studentGroup);
        }
    }

    // --------------------------------------------------
    // DELETE - POST
    // Deletes a group and its members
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
            _logger.LogWarning(
                "Student group {GroupId} was not found for deletion.",
                id);

            return NotFound();
        }

        int courseSessionId =
            studentGroup.CourseSessionId;

        try
        {
            if (studentGroup.Members != null &&
                studentGroup.Members.Any())
            {
                _context.GroupMembers.RemoveRange(
                    studentGroup.Members);
            }

            _context.StudentGroups.Remove(studentGroup);
            _context.SaveChanges();

            _logger.LogInformation(
                "Student group {GroupId} was deleted.",
                id);

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId = courseSessionId
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while deleting student group {GroupId}.",
                id);

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId = courseSessionId
                });
        }
    }

    // --------------------------------------------------
    // JOIN GROUP - POST
    // Adds the current student to a group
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
                "CourseSession");
        }

        var courseMember =
            _context.CourseMembers.Find(
                courseMemberId.Value);

        var group =
            _context.StudentGroups.Find(groupId);

        if (courseMember == null ||
            group == null)
        {
            _logger.LogWarning(
                "Unable to join student group {GroupId}. Member or group was not found.",
                groupId);

            return NotFound();
        }

        var alreadyInGroup =
            _context.GroupMembers.Any(m =>
                m.StudentGroupId == groupId &&
                m.Email.ToLower() ==
                courseMember.Email.ToLower());

        if (alreadyInGroup)
        {
            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        group.CourseSessionId
                });
        }

        var groupMember = new GroupMember
        {
            Name = courseMember.Name,
            Email = courseMember.Email,
            StudentGroupId = group.Id
        };

        _context.GroupMembers.Add(groupMember);
        _context.SaveChanges();

        _logger.LogInformation(
            "A course member joined student group {GroupId}.",
            groupId);

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId =
                    group.CourseSessionId
            });
    }

    // --------------------------------------------------
    // LEAVE GROUP - POST
    // Removes the current student from a group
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
                "CourseSession");
        }

        var courseMember =
            _context.CourseMembers.Find(
                courseMemberId.Value);

        var group =
            _context.StudentGroups.Find(groupId);

        if (courseMember == null ||
            group == null)
        {
            _logger.LogWarning(
                "Unable to leave student group {GroupId}. Member or group was not found.",
                groupId);

            return NotFound();
        }

        var groupMember =
            _context.GroupMembers.FirstOrDefault(m =>
                m.StudentGroupId == groupId &&
                m.Email.ToLower() ==
                courseMember.Email.ToLower());

        if (groupMember != null)
        {
            _context.GroupMembers.Remove(groupMember);
            _context.SaveChanges();

            _logger.LogInformation(
                "A course member left student group {GroupId}.",
                groupId);
        }

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId =
                    group.CourseSessionId
            });
    }
}
