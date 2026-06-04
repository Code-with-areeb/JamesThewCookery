using JamesThewCookery.Data;
using JamesThewCookery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

[Authorize(Roles = "Member,Admin")]
public class SubscriptionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SubscriptionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var subscriptions = await _context.Subscriptions
            .Where(subscription => subscription.UserId == user.Id)
            .OrderByDescending(subscription => subscription.StartedAt)
            .ToListAsync();

        return View(subscriptions);
    }

    [HttpGet]
    public IActionResult Select()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Select(SubscriptionPlan plan)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var now = DateTime.UtcNow;
        var subscription = new Subscription
        {
            UserId = user.Id,
            Plan = plan,
            Price = plan == SubscriptionPlan.Yearly ? 100m : 10m,
            StartedAt = now,
            ExpiresAt = plan == SubscriptionPlan.Yearly ? now.AddYears(1) : now.AddMonths(1),
            IsActive = true
        };

        // This eProject uses simulated checkout: selecting a plan immediately activates it.
        var existing = await _context.Subscriptions
            .Where(item => item.UserId == user.Id && item.IsActive)
            .ToListAsync();

        foreach (var item in existing)
        {
            item.IsActive = false;
        }

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = "Subscription activated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
