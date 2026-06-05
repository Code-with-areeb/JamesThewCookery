using System.Diagnostics;
using JamesThewCookery.Data;
using JamesThewCookery.Models;
using JamesThewCookery.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedRecipes = await _context.Recipes
                .Include(recipe => recipe.Author)
                .Where(recipe => recipe.IsApproved)
                .OrderByDescending(recipe => recipe.CreatedAt)
                .Take(6)
                .ToListAsync(),
            TrendingTips = await _context.Tips
                .Include(tip => tip.Author)
                .Where(tip => tip.IsApproved)
                .OrderByDescending(tip => tip.CreatedAt)
                .Take(6)
                .ToListAsync(),
            ActiveContests = await _context.Contests
                .Include(contest => contest.Entries)
                .OrderByDescending(contest => contest.StartsAt)
                .Take(3)
                .ToListAsync(),
            Announcements = await _context.Announcements
                .Where(announcement => announcement.IsActive)
                .OrderByDescending(announcement => announcement.PublishedAt)
                .Take(3)
                .ToListAsync(),
            Testimonials = await _context.Feedbacks
                .OrderByDescending(feedback => feedback.CreatedAt)
                .Take(3)
                .ToListAsync(),
            FAQs = await _context.FAQs
                .Where(faq => faq.IsActive)
                .OrderBy(faq => faq.DisplayOrder)
                .Take(5)
                .ToListAsync(),
            RecipeCount = await _context.Recipes.CountAsync(),
            TipCount = await _context.Tips.CountAsync(),
            ContestCount = await _context.Contests.CountAsync(),
            MemberCount = await _context.Users.CountAsync(),
            FeedbackCount = await _context.Feedbacks.CountAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
