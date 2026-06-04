using JamesThewCookery.Data;
using JamesThewCookery.Models;
using JamesThewCookery.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

public class ContestsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ContestsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var contests = await _context.Contests
            .Include(contest => contest.Entries)
            .OrderByDescending(contest => contest.StartsAt)
            .ToListAsync();

        return View(contests);
    }

    public async Task<IActionResult> Details(int id)
    {
        var contest = await _context.Contests
            .Include(item => item.Entries)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (contest is null)
        {
            return NotFound();
        }

        return View(contest);
    }

    [HttpGet]
    public async Task<IActionResult> Enter(int id)
    {
        var contest = await _context.Contests.FirstOrDefaultAsync(item => item.Id == id);
        if (contest is null || contest.Status != ContestStatus.Open || contest.EndsAt < DateTime.UtcNow)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        return View(new ContestEntryFormViewModel
        {
            ContestId = contest.Id,
            ContestTitle = contest.Title,
            ParticipantName = user?.FullName ?? string.Empty,
            ParticipantEmail = user?.Email
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enter(ContestEntryFormViewModel model)
    {
        var contest = await _context.Contests.FirstOrDefaultAsync(item => item.Id == model.ContestId);
        if (contest is null || contest.Status != ContestStatus.Open || contest.EndsAt < DateTime.UtcNow)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.ContestTitle = contest.Title;
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        _context.ContestEntries.Add(new ContestEntry
        {
            ContestId = contest.Id,
            ParticipantName = model.ParticipantName,
            ParticipantEmail = model.ParticipantEmail,
            EntryDescription = model.EntryDescription,
            SubmittedAt = DateTime.UtcNow,
            UserId = user?.Id
        });

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Contest entry submitted successfully.";
        return RedirectToAction(nameof(Details), new { id = contest.Id });
    }
}
