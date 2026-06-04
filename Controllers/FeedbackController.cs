using JamesThewCookery.Data;
using JamesThewCookery.Models;
using JamesThewCookery.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JamesThewCookery.Controllers;

public class FeedbackController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public FeedbackController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(new FeedbackFormViewModel
        {
            Name = user?.FullName ?? string.Empty,
            Email = user?.Email
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FeedbackFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        _context.Feedbacks.Add(new Feedback
        {
            Name = model.Name,
            Email = model.Email,
            Message = model.Message,
            CreatedAt = DateTime.UtcNow,
            UserId = user?.Id
        });

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Thank you for your feedback.";
        return RedirectToAction("Index", "Home");
    }
}
