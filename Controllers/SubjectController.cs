using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class SubjectController : Controller
{
    private readonly AppDbContext _context;

    public SubjectController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Subjects.Include(s => s.Instructor).ToListAsync());
    }

    public IActionResult Create()
    {
        ViewBag.InstructorId = new SelectList(_context.Instructors, "Id", "Name");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Subject subject)
    {
        _context.Add(subject);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}