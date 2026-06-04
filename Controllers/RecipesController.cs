using JamesThewCookery.Data;
using JamesThewCookery.Models;
using JamesThewCookery.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public RecipesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var canSeeMembersOnly = User.Identity?.IsAuthenticated == true;
        var recipes = _context.Recipes
            .Include(recipe => recipe.Author)
            .Where(recipe => recipe.IsApproved && (recipe.IsFree || canSeeMembersOnly));

        if (!string.IsNullOrWhiteSpace(search))
        {
            recipes = recipes.Where(recipe =>
                recipe.Title.Contains(search) ||
                recipe.Description.Contains(search));
        }

        ViewData["Search"] = search;
        return View(await recipes.OrderByDescending(recipe => recipe.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var canSeeMembersOnly = User.Identity?.IsAuthenticated == true;
        var recipe = await _context.Recipes
            .Include(item => item.Author)
            .FirstOrDefaultAsync(item => item.Id == id && item.IsApproved && (item.IsFree || canSeeMembersOnly));

        if (recipe is null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    [Authorize(Roles = "Member,Admin")]
    public async Task<IActionResult> MyRecipes()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var recipes = await _context.Recipes
            .Where(recipe => recipe.AuthorId == user.Id)
            .OrderByDescending(recipe => recipe.CreatedAt)
            .ToListAsync();

        return View(recipes);
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new RecipeFormViewModel());
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecipeFormViewModel model)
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

        _context.Recipes.Add(new Recipe
        {
            Title = model.Title,
            Description = model.Description,
            Ingredients = model.Ingredients,
            Instructions = model.Instructions,
            ImageUrl = model.ImageUrl,
            IsFree = model.IsFree,
            IsApproved = true,
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Recipe added successfully.";
        return RedirectToAction(nameof(MyRecipes));
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await FindEditableRecipeAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        return View(new RecipeFormViewModel
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Ingredients = recipe.Ingredients,
            Instructions = recipe.Instructions,
            ImageUrl = recipe.ImageUrl,
            IsFree = recipe.IsFree,
            IsApproved = recipe.IsApproved
        });
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecipeFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var recipe = await FindEditableRecipeAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        recipe.Title = model.Title;
        recipe.Description = model.Description;
        recipe.Ingredients = model.Ingredients;
        recipe.Instructions = model.Instructions;
        recipe.ImageUrl = model.ImageUrl;
        recipe.IsFree = model.IsFree;
        recipe.UpdatedAt = DateTime.UtcNow;

        if (User.IsInRole(DbInitializer.AdminRole))
        {
            recipe.IsApproved = model.IsApproved;
        }

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Recipe updated successfully.";
        return RedirectToAction(User.IsInRole(DbInitializer.AdminRole) ? "Recipes" : nameof(MyRecipes), User.IsInRole(DbInitializer.AdminRole) ? "Admin" : "Recipes");
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await FindEditableRecipeAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var recipe = await FindEditableRecipeAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Recipe deleted successfully.";
        return RedirectToAction(User.IsInRole(DbInitializer.AdminRole) ? "Recipes" : nameof(MyRecipes), User.IsInRole(DbInitializer.AdminRole) ? "Admin" : "Recipes");
    }

    private async Task<Recipe?> FindEditableRecipeAsync(int id)
    {
        var recipe = await _context.Recipes.FirstOrDefaultAsync(item => item.Id == id);
        if (recipe is null)
        {
            return null;
        }

        if (User.IsInRole(DbInitializer.AdminRole))
        {
            return recipe;
        }

        var user = await _userManager.GetUserAsync(User);
        return user is not null && recipe.AuthorId == user.Id ? recipe : null;
    }
}
