using JamesThewCookery.Data;
using JamesThewCookery.Models;
using JamesThewCookery.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

public class TipsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TipsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var canSeeMembersOnly = User.Identity?.IsAuthenticated == true;
        var tips = _context.Tips
            .Include(tip => tip.Author)
            .Where(tip => tip.IsApproved && (tip.IsFree || canSeeMembersOnly));

        if (!string.IsNullOrWhiteSpace(search))
        {
            tips = tips.Where(tip =>
                tip.Title.Contains(search) ||
                tip.Content.Contains(search));
        }

        ViewData["Search"] = search;
        return View(await tips.OrderByDescending(tip => tip.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var canSeeMembersOnly = User.Identity?.IsAuthenticated == true;
        var tip = await _context.Tips
            .Include(item => item.Author)
            .FirstOrDefaultAsync(item => item.Id == id && item.IsApproved && (item.IsFree || canSeeMembersOnly));

        if (tip is null)
        {
            return NotFound();
        }

        return View(tip);
    }

    [Authorize(Roles = "Member,Admin")]
    public async Task<IActionResult> MyTips()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var tips = await _context.Tips
            .Where(tip => tip.AuthorId == user.Id)
            .OrderByDescending(tip => tip.CreatedAt)
            .ToListAsync();

        return View(tips);
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new TipFormViewModel());
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TipFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.Tips.Add(new Tip
        {
            Title = model.Title,
            Content = model.Content,
            IsFree = model.IsFree,
            IsApproved = true,
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Tip added successfully.";
        return RedirectToAction(nameof(MyTips));
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var tip = await FindEditableTipAsync(id);
        if (tip is null)
        {
            return NotFound();
        }

        return View(new TipFormViewModel
        {
            Id = tip.Id,
            Title = tip.Title,
            Content = tip.Content,
            IsFree = tip.IsFree,
            IsApproved = tip.IsApproved
        });
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TipFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var tip = await FindEditableTipAsync(id);
        if (tip is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        tip.Title = model.Title;
        tip.Content = model.Content;
        tip.IsFree = model.IsFree;
        tip.UpdatedAt = DateTime.UtcNow;

        if (User.IsInRole(DbInitializer.AdminRole))
        {
            tip.IsApproved = model.IsApproved;
        }

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Tip updated successfully.";
        return RedirectToAction(User.IsInRole(DbInitializer.AdminRole) ? "Tips" : nameof(MyTips), User.IsInRole(DbInitializer.AdminRole) ? "Admin" : "Tips");
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var tip = await FindEditableTipAsync(id);
        if (tip is null)
        {
            return NotFound();
        }

        return View(tip);
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tip = await FindEditableTipAsync(id);
        if (tip is null)
        {
            return NotFound();
        }

        _context.Tips.Remove(tip);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Tip deleted successfully.";
        return RedirectToAction(User.IsInRole(DbInitializer.AdminRole) ? "Tips" : nameof(MyTips), User.IsInRole(DbInitializer.AdminRole) ? "Admin" : "Tips");
    }

    private async Task<Tip?> FindEditableTipAsync(int id)
    {
        var tip = await _context.Tips.FirstOrDefaultAsync(item => item.Id == id);
        if (tip is null)
        {
            return null;
        }

        if (User.IsInRole(DbInitializer.AdminRole))
        {
            return tip;
        }

        var user = await _userManager.GetUserAsync(User);
        return user is not null && tip.AuthorId == user.Id ? tip : null;
    }
}
