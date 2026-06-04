using JamesThewCookery.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

public class FAQController : Controller
{
    private readonly ApplicationDbContext _context;

    public FAQController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var faqs = await _context.FAQs
            .Where(item => item.IsActive)
            .OrderBy(item => item.DisplayOrder)
            .ThenBy(item => item.Question)
            .ToListAsync();

        return View(faqs);
    }
}
