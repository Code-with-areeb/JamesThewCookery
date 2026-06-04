using JamesThewCookery.Models;
using Microsoft.AspNetCore.Identity;

namespace JamesThewCookery.Data;

public static class DbInitializer
{
    public const string AdminRole = "Admin";
    public const string MemberRole = "Member";

    public const string AdminEmail = "admin@jamesthewcookery.local";
    public const string AdminPassword = "Admin@12345!";
    public const string UserEmail = "user@jamesthewcookery.local";
    public const string UserPassword = "User@12345!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var context = services.GetRequiredService<ApplicationDbContext>();

        await EnsureRoleAsync(roleManager, AdminRole);
        await EnsureRoleAsync(roleManager, MemberRole);

        var admin = await EnsureUserAsync(
            userManager,
            AdminEmail,
            AdminPassword,
            "James Thew",
            AdminRole);

        var member = await EnsureUserAsync(
            userManager,
            UserEmail,
            UserPassword,
            "Sample Member",
            MemberRole);

        await SeedSampleContentAsync(context, admin, member);
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string roleName)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not seed {email}: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            await userManager.AddToRoleAsync(user, roleName);
        }

        return user;
    }

    private static async Task SeedSampleContentAsync(
        ApplicationDbContext context,
        ApplicationUser admin,
        ApplicationUser member)
    {
        // These records make the first run useful for demos without requiring manual data entry.
        if (!context.Recipes.Any())
        {
            context.Recipes.AddRange(
                new Recipe
                {
                    Title = "Classic Tomato Pasta",
                    Description = "A bright weeknight pasta with garlic, tomato, basil, and olive oil.",
                    Ingredients = "Pasta, tomatoes, garlic, basil, olive oil, salt, black pepper",
                    Instructions = "Cook pasta. Simmer tomatoes with garlic and olive oil. Toss together and finish with basil.",
                    IsFree = true,
                    IsApproved = true,
                    AuthorId = admin.Id
                },
                new Recipe
                {
                    Title = "Member Roast Chicken",
                    Description = "A members-only roast chicken recipe with crisp skin and pan gravy.",
                    Ingredients = "Whole chicken, butter, herbs, lemon, onion, stock",
                    Instructions = "Season the chicken, roast until golden, rest, and prepare gravy from pan juices.",
                    IsFree = false,
                    IsApproved = true,
                    AuthorId = admin.Id
                });
        }

        if (!context.Tips.Any())
        {
            context.Tips.AddRange(
                new Tip
                {
                    Title = "Salt Pasta Water Properly",
                    Content = "Season pasta water until it tastes pleasantly salty before adding pasta.",
                    IsFree = true,
                    IsApproved = true,
                    AuthorId = admin.Id
                },
                new Tip
                {
                    Title = "Rest Meat Before Slicing",
                    Content = "Let roasted meat rest so juices redistribute before carving.",
                    IsFree = false,
                    IsApproved = true,
                    AuthorId = admin.Id
                });
        }

        if (!context.Subscriptions.Any())
        {
            context.Subscriptions.Add(new Subscription
            {
                UserId = member.Id,
                Plan = SubscriptionPlan.Monthly,
                Price = 10m,
                StartedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMonths(1),
                IsActive = true
            });
        }

        if (!context.Contests.Any())
        {
            context.Contests.Add(new Contest
            {
                Title = "Best Home Comfort Dish",
                Description = "Submit your favorite comfort food idea for James Thew's monthly cooking contest.",
                StartsAt = DateTime.UtcNow.Date,
                EndsAt = DateTime.UtcNow.Date.AddDays(30),
                Status = ContestStatus.Open
            });
        }

        if (!context.Announcements.Any())
        {
            context.Announcements.Add(new Announcement
            {
                Title = "Welcome to James Thew Cookery",
                Message = "New recipes, practical tips, and cooking contests will be published regularly.",
                PublishedAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        if (!context.FAQs.Any())
        {
            context.FAQs.AddRange(
                new FAQ
                {
                    Question = "Can guests view recipes?",
                    Answer = "Guests can view all recipes and tips marked as free.",
                    DisplayOrder = 1,
                    IsActive = true
                },
                new FAQ
                {
                    Question = "How do subscriptions work?",
                    Answer = "This eProject uses a simulated monthly or yearly subscription selection.",
                    DisplayOrder = 2,
                    IsActive = true
                });
        }

        await context.SaveChangesAsync();
    }
}
