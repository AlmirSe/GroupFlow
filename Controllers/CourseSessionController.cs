using Microsoft.AspNetCore.Mvc;
using GroupFlow.Data;

namespace GroupFlow.Controllers;

public class CourseSessionController : Controller
{
    private readonly GroupFlowDbContext _context;

    public CourseSessionController(GroupFlowDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var courseSessions = _context.CourseSessions.ToList();

        return View(courseSessions);
    }

    public IActionResult Create()
    {
        return View();
    }
}
