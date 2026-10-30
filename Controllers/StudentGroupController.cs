using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GroupFlow.Data;
using GroupFlow.Models;
using GroupFlow.Repositories;
using GroupFlow.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GroupFlow.Controllers;

[Authorize]
public class StudentGroupController : Controller
{
    private readonly IStudentGroupRepository _repository;
    private readonly GroupFlowDbContext _context;
    private readonly ILogger<StudentGroupController> _logger;
    private readonly UserManager<IdentityUser> _userManager;

    public StudentGroupController(
        IStudentGroupRepository repository,
        GroupFlowDbContext context,
        ILogger<StudentGroupController> logger,
        UserManager<IdentityUser> userManager)
    {
        _repository = repository;
        _context = context;
        _logger = logger;
        _userManager = userManager;
    }

    // --------------------------------------------------
    // INDEX
    // Displays groups and supports multi-parameter search
    // --------------------------------------------------
    public async Task<IActionResult> Index(
        int courseSessionId,
        string? groupNameSearch,
        string? projectTopicSearch)
    {
        _logger.LogInformation(
            "Loading student groups for course {CourseSessionId}",
            courseSessionId);

        var groups =
            await _repository.GetByCourseAsync(
                courseSessionId,
                groupNameSearch,
                projectTopicSearch);

        var courrentUserId = _userManager.GetUserId(User);

        var courseMemberId = await _context.CourseMembers
            .Where(m => m.CourseSessionId == courseSessionId &&
                        m.UserId == courrentUserId)
            .Select(m => (int?)m.Id)
            .FirstOrDefaultAsync();

        string? currentMemberEmail = null;

        if (courseMemberId != null)
        {
            var currentMember =
                await _context.CourseMembers.FindAsync(
                    courseMemberId.Value);

            currentMemberEmail = currentMember?.Email;
        }

        var viewModel = new StudentGroupIndexViewModel
        {
            CourseSessionId = courseSessionId,
            Groups = groups,
            CurrentCourseMemberId = courseMemberId,
            CurrentMemberEmail = currentMemberEmail,
            GroupNameSearch = groupNameSearch,
            ProjectTopicSearch = projectTopicSearch
        };
        ViewBag.CurrentUserId = _userManager.GetUserId(User);

        return View(viewModel);
    }

    // --------------------------------------------------
    // CREATE - GET
    // --------------------------------------------------
    [HttpGet]
    public IActionResult Create(int courseSessionId)
    {
        ViewBag.CourseSessionId = courseSessionId;
        return View();
    }

    // --------------------------------------------------
    // CREATE - POST
    // --------------------------------------------------
   
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(
    StudentGroup studentGroup)
{
    if (!ModelState.IsValid)
    {
        ViewBag.CourseSessionId = studentGroup.CourseSessionId;

        _logger.LogWarning(
            "Invalid data when creating a student group.");

        return View(studentGroup);
    }

    try
    {
        var currentUserId = _userManager.GetUserId(User);

        // Find the logged-in user's membership in this course.
        var courseMemberId = await _context.CourseMembers
            .Where(m => m.CourseSessionId == studentGroup.CourseSessionId &&
                        m.UserId == currentUserId)
            .Select(m => (int?)m.Id)
            .FirstOrDefaultAsync();

        // User must belong to the course.
        if (courseMemberId == null)
        {
            ModelState.AddModelError(
                "",
                "You must join the course before creating a group.");

            ViewBag.CourseSessionId = studentGroup.CourseSessionId;
            return View(studentGroup);
        }

        // User can only belong to one group per course.
        var alreadyHasGroup =
            await _repository.MemberHasGroupInCourseAsync(
                courseMemberId.Value,
                studentGroup.CourseSessionId);

        if (alreadyHasGroup)
        {
            ModelState.AddModelError(
                "",
                "You can only create or join one group per course.");

            ViewBag.CourseSessionId = studentGroup.CourseSessionId;
            return View(studentGroup);
        }

        // Set the group owner.
        studentGroup.OwnerUserId = currentUserId;

        // Create the group.
        await _repository.AddAsync(studentGroup);

        // Automatically add the creator as a group member.
        var membership = new GroupMembership
        {
            CourseMemberId = courseMemberId.Value,
            StudentGroupId = studentGroup.Id
        };

        await _repository.AddMembershipAsync(membership);

        _logger.LogInformation(
            "Student group {GroupId} was created.",
            studentGroup.Id);

        return RedirectToAction(
            nameof(Index),
            new
            {
                courseSessionId = studentGroup.CourseSessionId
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

        ViewBag.CourseSessionId = studentGroup.CourseSessionId;

        return View(studentGroup);
    }
}

    // --------------------------------------------------
    // EDIT - GET
    // --------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var studentGroup =
            await _repository.GetByIdAsync(id);

        if (studentGroup == null)
        {
            _logger.LogWarning(
                "Student group {GroupId} was not found.",
                id);

            return NotFound();
        }

        if (studentGroup.OwnerUserId != _userManager.GetUserId(User))
        {
            _logger.LogWarning(
                "User {UserId} attempted to edit student group {GroupId} without permission.",
                _userManager.GetUserId(User),
                id);

            return Forbid();
        }

        return View(studentGroup);
    }

    // --------------------------------------------------
    // EDIT - POST
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        StudentGroup studentGroup)
    {
        var existingGroup = await _repository.GetByIdAsync(studentGroup.Id);

        if (existingGroup == null)
        {
            _logger.LogWarning(
                "Student group {GroupId} was not found for editing.",
                studentGroup.Id);

            return NotFound();
        }

        if (existingGroup.OwnerUserId != _userManager.GetUserId(User))
        {
            _logger.LogWarning(
                "User {UserId} attempted to edit student group {GroupId} without permission.",
                _userManager.GetUserId(User),
                studentGroup.Id);

            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(studentGroup);
        }

        try
        {
            await _repository.UpdateAsync(studentGroup);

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
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var studentGroup =
            await _repository.GetWithRelationsAsync(id);

        if (studentGroup == null)
        {
            _logger.LogWarning(
                "Student group {GroupId} was not found for deletion.",
                id);

            return NotFound();
        }
        if (studentGroup.OwnerUserId != _userManager.GetUserId(User))
        {
            _logger.LogWarning(
                "User {UserId} attempted to delete student group {GroupId} without permission.",
                _userManager.GetUserId(User),
                id);

            return Forbid();
        }

        var courseSessionId =
            studentGroup.CourseSessionId;

        try
        {
            await _repository.DeleteAsync(studentGroup);

            _logger.LogInformation(
                "Student group {GroupId} was deleted.",
                id);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while deleting student group {GroupId}.",
                id);

            TempData["Error"] =
                "Unable to delete the group. Please try again.";
        }

        return RedirectToAction(
            nameof(Index),
            new { courseSessionId });
    }

    // --------------------------------------------------
    // JOIN GROUP - POST
    // Complex server-side domain rules:
    // 1. Student and group must belong to the same course.
    // 2. Student can only belong to one group per course.
    // 3. A group can have maximum 5 members.
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> JoinGroup(int groupId)
    {
        var group = await _repository.GetByIdAsync(groupId);

        if (group == null)
        {
            _logger.LogWarning(
                "Unable to join student group {GroupId}. Group was not found.",
                groupId);

            return NotFound();
        }
        var currentUserId = _userManager.GetUserId(User);
        
        var courseMemberId = await _context.CourseMembers
            .Where(m => m.CourseSessionId == group.CourseSessionId &&
                        m.UserId == currentUserId)
            .Select(m => (int?)m.Id)
            .FirstOrDefaultAsync();

        if (courseMemberId == null)
        {
            return RedirectToAction(
                "Join",
                "CourseSession");
        }

        var courseMember =
            await _context.CourseMembers.FindAsync(
                courseMemberId.Value);

       

        if (courseMember == null || group == null)
        {
            _logger.LogWarning(
                "Unable to join student group {GroupId}. Member or group was not found.",
                groupId);

            return NotFound();
        }

        // RULE 1:
        // Student and group must belong to the same course.
        if (courseMember.CourseSessionId !=
            group.CourseSessionId)
        {
            _logger.LogWarning(
                "Course member {CourseMemberId} tried to join group {GroupId} from another course.",
                courseMember.Id,
                group.Id);

            TempData["Error"] =
                "You can only join groups that belong to your course.";

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        courseMember.CourseSessionId
                });
        }

        // Check whether the student is already
        // a member of this exact group.
        var alreadyInThisGroup =
            await _repository.MembershipExistsAsync(
                courseMember.Id,
                group.Id);

        if (alreadyInThisGroup)
        {
            TempData["Error"] =
                "You are already a member of this group.";

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        group.CourseSessionId
                });
        }

        // RULE 2:
        // Student can only belong to one group per course.
        var alreadyHasGroupInCourse =
            await _repository.MemberHasGroupInCourseAsync(
                courseMember.Id,
                group.CourseSessionId);

        if (alreadyHasGroupInCourse)
        {
            _logger.LogWarning(
                "Course member {CourseMemberId} tried to join more than one group in course {CourseSessionId}.",
                courseMember.Id,
                group.CourseSessionId);

            TempData["Error"] =
                "You can only be a member of one group per course.";

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        group.CourseSessionId
                });
        }

        // RULE 3:
        // A group can have maximum 5 members.
        var memberCount =
            await _repository.GetGroupMemberCountAsync(
                group.Id);

        if (memberCount >= 5)
        {
            _logger.LogWarning(
                "Course member {CourseMemberId} tried to join full group {GroupId}.",
                courseMember.Id,
                group.Id);

            TempData["Error"] =
                "This group is full. A group can have a maximum of 5 members.";

            return RedirectToAction(
                nameof(Index),
                new
                {
                    courseSessionId =
                        group.CourseSessionId
                });
        }

        var membership = new GroupMembership
        {
            CourseMemberId = courseMember.Id,
            StudentGroupId = group.Id
        };

        await _repository.AddMembershipAsync(
            membership);

        _logger.LogInformation(
            "Course member {CourseMemberId} joined student group {GroupId}.",
            courseMember.Id,
            group.Id);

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
    // --------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LeaveGroup(int groupId)
    {
        var group = await _repository.GetByIdAsync(groupId);

        if (group == null)
        {
            _logger.LogWarning(
                "Unable to leave student group {GroupId}. Group was not found.",
                groupId);

            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);

        var courseMemberId = await _context.CourseMembers
            .Where(m => m.CourseSessionId == group.CourseSessionId &&
                        m.UserId == currentUserId)
            .Select(m => (int?)m.Id)
            .FirstOrDefaultAsync();

        if (courseMemberId == null)
        {
            return RedirectToAction(
                "Join",
                "CourseSession");
        }


        var membership =
            await _repository.GetMembershipAsync(
                courseMemberId.Value,
                group.Id);

        if (membership != null)
        {
            await _repository.RemoveMembershipAsync(
                membership);

            _logger.LogInformation(
                "Course member {CourseMemberId} left student group {GroupId}.",
                courseMemberId.Value,
                group.Id);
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
