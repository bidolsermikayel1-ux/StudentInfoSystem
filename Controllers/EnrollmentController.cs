using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class EnrollmentController : Controller
{
    private readonly AppDbContext _context;

    public EnrollmentController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Subject)
            .ToListAsync());
    }

    public IActionResult Create()
    {
        ViewBag.StudentId = new SelectList(_context.Students, "Id", "Name");
        ViewBag.SubjectId = new SelectList(_context.Subjects, "Id", "Title");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Enrollment enrollment)
    {
        _context.Add(enrollment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}