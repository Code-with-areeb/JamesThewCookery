using JamesThewCookery.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

public class AnnouncementsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnnouncementsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var announcements = await _context.Announcements
            .Where(item => item.IsActive)
            .OrderByDescending(item => item.PublishedAt)
            .ToListAsync();

        return View(announcements);
    }
}
