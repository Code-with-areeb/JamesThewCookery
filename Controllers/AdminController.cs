using JamesThewCookery.Data;
using JamesThewCookery.Models;
using JamesThewCookery.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        return View(new AdminDashboardViewModel
        {
            UserCount = await _userManager.Users.CountAsync(),
            ActiveUserCount = await _userManager.Users.CountAsync(user => user.IsActive),
            RecipeCount = await _context.Recipes.CountAsync(),
            FreeRecipeCount = await _context.Recipes.CountAsync(recipe => recipe.IsFree),
            MemberRecipeCount = await _context.Recipes.CountAsync(recipe => !recipe.IsFree),
            HiddenRecipeCount = await _context.Recipes.CountAsync(recipe => !recipe.IsApproved),
            TipCount = await _context.Tips.CountAsync(),
            FreeTipCount = await _context.Tips.CountAsync(tip => tip.IsFree),
            MemberTipCount = await _context.Tips.CountAsync(tip => !tip.IsFree),
            ContestCount = await _context.Contests.CountAsync(),
            OpenContestCount = await _context.Contests.CountAsync(contest => contest.Status == ContestStatus.Open),
            ContestEntryCount = await _context.ContestEntries.CountAsync(),
            AnnouncementCount = await _context.Announcements.CountAsync(),
            FeedbackCount = await _context.Feedbacks.CountAsync(),
            FAQCount = await _context.FAQs.CountAsync(),
            RecentRecipes = await _context.Recipes
                .Include(recipe => recipe.Author)
                .OrderByDescending(recipe => recipe.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentTips = await _context.Tips
                .Include(tip => tip.Author)
                .OrderByDescending(tip => tip.CreatedAt)
                .Take(4)
                .ToListAsync(),
            RecentContests = await _context.Contests
                .Include(contest => contest.Entries)
                .OrderByDescending(contest => contest.StartsAt)
                .Take(4)
                .ToListAsync(),
            RecentFeedback = await _context.Feedbacks
                .Include(feedback => feedback.User)
                .OrderByDescending(feedback => feedback.CreatedAt)
                .Take(4)
                .ToListAsync()
        });
    }

    public async Task<IActionResult> Users()
    {
        return View(await _userManager.Users.OrderBy(user => user.FullName).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserStatus(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is not null && user.Email != DbInitializer.AdminEmail)
        {
            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
        }

        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Recipes()
    {
        var recipes = await _context.Recipes
            .Include(recipe => recipe.Author)
            .OrderByDescending(recipe => recipe.CreatedAt)
            .ToListAsync();

        return View(recipes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRecipeFree(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe is not null)
        {
            recipe.IsFree = !recipe.IsFree;
            recipe.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Recipes));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRecipeApproval(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe is not null)
        {
            recipe.IsApproved = !recipe.IsApproved;
            recipe.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Recipes));
    }

    public async Task<IActionResult> Tips()
    {
        var tips = await _context.Tips
            .Include(tip => tip.Author)
            .OrderByDescending(tip => tip.CreatedAt)
            .ToListAsync();

        return View(tips);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleTipFree(int id)
    {
        var tip = await _context.Tips.FindAsync(id);
        if (tip is not null)
        {
            tip.IsFree = !tip.IsFree;
            tip.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Tips));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleTipApproval(int id)
    {
        var tip = await _context.Tips.FindAsync(id);
        if (tip is not null)
        {
            tip.IsApproved = !tip.IsApproved;
            tip.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Tips));
    }

    public async Task<IActionResult> Contests()
    {
        return View(await _context.Contests
            .Include(contest => contest.Entries)
            .OrderByDescending(contest => contest.StartsAt)
            .ToListAsync());
    }

    [HttpGet]
    public IActionResult CreateContest()
    {
        return View("ContestForm", new ContestFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateContest(ContestFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("ContestForm", model);
        }

        _context.Contests.Add(new Contest
        {
            Title = model.Title,
            Description = model.Description,
            StartsAt = model.StartsAt,
            EndsAt = model.EndsAt,
            Status = model.Status,
            WinnerName = model.WinnerName
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Contests));
    }

    [HttpGet]
    public async Task<IActionResult> EditContest(int id)
    {
        var contest = await _context.Contests.FindAsync(id);
        if (contest is null)
        {
            return NotFound();
        }

        return View("ContestForm", new ContestFormViewModel
        {
            Id = contest.Id,
            Title = contest.Title,
            Description = contest.Description,
            StartsAt = contest.StartsAt,
            EndsAt = contest.EndsAt,
            Status = contest.Status,
            WinnerName = contest.WinnerName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditContest(int id, ContestFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var contest = await _context.Contests.FindAsync(id);
        if (contest is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("ContestForm", model);
        }

        contest.Title = model.Title;
        contest.Description = model.Description;
        contest.StartsAt = model.StartsAt;
        contest.EndsAt = model.EndsAt;
        contest.Status = model.Status;
        contest.WinnerName = model.WinnerName;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Contests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteContest(int id)
    {
        var contest = await _context.Contests.FindAsync(id);
        if (contest is not null)
        {
            _context.Contests.Remove(contest);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Contests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnnounceWinner(int id, string winnerName)
    {
        var contest = await _context.Contests.FindAsync(id);
        if (contest is not null && !string.IsNullOrWhiteSpace(winnerName))
        {
            contest.WinnerName = winnerName;
            contest.Status = ContestStatus.WinnerAnnounced;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Contests));
    }

    public async Task<IActionResult> ContestEntries()
    {
        return View(await _context.ContestEntries
            .Include(entry => entry.Contest)
            .Include(entry => entry.User)
            .OrderByDescending(entry => entry.SubmittedAt)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteContestEntry(int id)
    {
        var entry = await _context.ContestEntries.FindAsync(id);
        if (entry is not null)
        {
            _context.ContestEntries.Remove(entry);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(ContestEntries));
    }

    public async Task<IActionResult> Announcements()
    {
        return View(await _context.Announcements.OrderByDescending(item => item.PublishedAt).ToListAsync());
    }

    [HttpGet]
    public IActionResult CreateAnnouncement()
    {
        return View("AnnouncementForm", new AnnouncementFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAnnouncement(AnnouncementFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("AnnouncementForm", model);
        }

        _context.Announcements.Add(new Announcement
        {
            Title = model.Title,
            Message = model.Message,
            IsActive = model.IsActive,
            PublishedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Announcements));
    }

    [HttpGet]
    public async Task<IActionResult> EditAnnouncement(int id)
    {
        var announcement = await _context.Announcements.FindAsync(id);
        if (announcement is null)
        {
            return NotFound();
        }

        return View("AnnouncementForm", new AnnouncementFormViewModel
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Message = announcement.Message,
            IsActive = announcement.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAnnouncement(int id, AnnouncementFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var announcement = await _context.Announcements.FindAsync(id);
        if (announcement is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("AnnouncementForm", model);
        }

        announcement.Title = model.Title;
        announcement.Message = model.Message;
        announcement.IsActive = model.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Announcements));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAnnouncement(int id)
    {
        var announcement = await _context.Announcements.FindAsync(id);
        if (announcement is not null)
        {
            _context.Announcements.Remove(announcement);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Announcements));
    }

    public async Task<IActionResult> Feedback()
    {
        return View(await _context.Feedbacks
            .Include(item => item.User)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFeedback(int id)
    {
        var feedback = await _context.Feedbacks.FindAsync(id);
        if (feedback is not null)
        {
            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Feedback));
    }

    public async Task<IActionResult> FAQs()
    {
        return View(await _context.FAQs.OrderBy(item => item.DisplayOrder).ToListAsync());
    }

    [HttpGet]
    public IActionResult CreateFAQ()
    {
        return View("FAQForm", new FAQFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFAQ(FAQFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("FAQForm", model);
        }

        _context.FAQs.Add(new FAQ
        {
            Question = model.Question,
            Answer = model.Answer,
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(FAQs));
    }

    [HttpGet]
    public async Task<IActionResult> EditFAQ(int id)
    {
        var faq = await _context.FAQs.FindAsync(id);
        if (faq is null)
        {
            return NotFound();
        }

        return View("FAQForm", new FAQFormViewModel
        {
            Id = faq.Id,
            Question = faq.Question,
            Answer = faq.Answer,
            DisplayOrder = faq.DisplayOrder,
            IsActive = faq.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFAQ(int id, FAQFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var faq = await _context.FAQs.FindAsync(id);
        if (faq is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("FAQForm", model);
        }

        faq.Question = model.Question;
        faq.Answer = model.Answer;
        faq.DisplayOrder = model.DisplayOrder;
        faq.IsActive = model.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(FAQs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFAQ(int id)
    {
        var faq = await _context.FAQs.FindAsync(id);
        if (faq is not null)
        {
            _context.FAQs.Remove(faq);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(FAQs));
    }
}
