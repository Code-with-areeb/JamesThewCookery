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
        SeedRecipes(context, admin.Id);
        SeedTips(context, admin.Id);
        SeedSubscriptions(context, member.Id);
        SeedContests(context);
        SeedAnnouncements(context);
        SeedFAQs(context);
        SeedFeedbacks(context, member.Id);

        await context.SaveChangesAsync();
        SeedContestEntries(context, member.Id);
        await context.SaveChangesAsync();
    }

    private static void SeedRecipes(ApplicationDbContext context, string adminId)
    {
        AddRecipeIfMissing(
            context,
            "Classic Tomato Basil Pasta",
            "A bright weeknight pasta with slow-simmered tomatoes, fresh basil, and a glossy olive oil finish.",
            "Spaghetti\nRipe tomatoes\nGarlic cloves\nFresh basil\nExtra virgin olive oil\nSea salt\nBlack pepper\nParmesan",
            "Boil pasta until al dente.\nGently cook garlic in olive oil.\nAdd tomatoes and simmer until thick.\nToss pasta through the sauce.\nFinish with basil, parmesan, and black pepper.",
            "https://images.unsplash.com/photo-1551183053-bf91a1d81141?auto=format&fit=crop&w=1200&q=85",
            true,
            adminId,
            DateTime.UtcNow.AddDays(-12));

        AddRecipeIfMissing(
            context,
            "Herb Butter Roast Chicken",
            "A premium member recipe for crisp skin, juicy meat, roasted vegetables, and quick pan gravy.",
            "Whole chicken\nSoft butter\nRosemary\nThyme\nLemon\nGarlic\nCarrots\nOnions\nChicken stock",
            "Dry the chicken skin properly.\nMix herbs, lemon zest, garlic, and butter.\nRub butter under and over the skin.\nRoast over vegetables until golden.\nRest for 15 minutes and make gravy from pan juices.",
            "https://images.unsplash.com/photo-1625944525533-473f1a3d54e7?auto=format&fit=crop&w=1200&q=85",
            false,
            adminId,
            DateTime.UtcNow.AddDays(-10));

        AddRecipeIfMissing(
            context,
            "Garlic Lemon Grilled Fish",
            "A light free recipe with quick marinade, clean citrus flavor, and restaurant-style grill marks.",
            "White fish fillets\nLemon juice\nGarlic\nOlive oil\nParsley\nPaprika\nSalt\nPepper",
            "Whisk lemon, garlic, oil, paprika, salt, and pepper.\nMarinate fish for 15 minutes.\nGrill on high heat until just cooked.\nRest briefly and finish with parsley.",
            "https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?auto=format&fit=crop&w=1200&q=85",
            true,
            adminId,
            DateTime.UtcNow.AddDays(-9));

        AddRecipeIfMissing(
            context,
            "Saffron Chicken Biryani",
            "Layered basmati rice, spiced chicken, saffron milk, fried onions, and dum-style finishing.",
            "Chicken\nBasmati rice\nYogurt\nBiryani spices\nSaffron\nMilk\nFried onions\nMint\nCoriander\nGhee",
            "Marinate chicken with yogurt and spices.\nParboil basmati rice with whole spices.\nLayer chicken, rice, herbs, onions, and saffron milk.\nSteam on low heat until fragrant and fluffy.\nRest before serving.",
            "https://images.unsplash.com/photo-1631515242808-497c3fbd3972?auto=format&fit=crop&w=1200&q=85",
            false,
            adminId,
            DateTime.UtcNow.AddDays(-8));

        AddRecipeIfMissing(
            context,
            "Creamy Mushroom Risotto",
            "A slow-stirred Italian risotto with mushrooms, parmesan, butter, and deep stock flavor.",
            "Arborio rice\nMushrooms\nVegetable stock\nOnion\nGarlic\nParmesan\nButter\nParsley",
            "Saute mushrooms until browned.\nToast rice with onion and garlic.\nAdd hot stock gradually while stirring.\nFinish with butter, parmesan, parsley, and black pepper.",
            "https://images.unsplash.com/photo-1476124369491-e7addf5db371?auto=format&fit=crop&w=1200&q=85",
            false,
            adminId,
            DateTime.UtcNow.AddDays(-7));

        AddRecipeIfMissing(
            context,
            "Street Style Chicken Tacos",
            "Smoky chicken, fresh salsa, lime crema, and quick pickled onions in warm tortillas.",
            "Chicken thighs\nCorn tortillas\nCumin\nSmoked paprika\nLime\nCabbage\nRed onion\nCoriander\nYogurt",
            "Season chicken with spices and lime.\nSear until charred and juicy.\nMix salsa and lime crema.\nWarm tortillas and build tacos with cabbage, onion, herbs, and chicken.",
            "https://images.unsplash.com/photo-1565299585323-38d6b0865b47?auto=format&fit=crop&w=1200&q=85",
            true,
            adminId,
            DateTime.UtcNow.AddDays(-6));

        AddRecipeIfMissing(
            context,
            "Chocolate Lava Cake",
            "A member dessert with a soft cake shell, molten chocolate center, and make-ahead notes.",
            "Dark chocolate\nButter\nEggs\nSugar\nFlour\nCocoa powder\nVanilla\nSalt",
            "Melt chocolate and butter.\nWhisk eggs and sugar until thick.\nFold in chocolate and flour.\nBake in buttered ramekins until edges set.\nServe immediately with cream or berries.",
            "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?auto=format&fit=crop&w=1200&q=85",
            false,
            adminId,
            DateTime.UtcNow.AddDays(-5));

        AddRecipeIfMissing(
            context,
            "Summer Garden Salad",
            "A colorful free salad with crisp vegetables, herbs, toasted seeds, and honey mustard dressing.",
            "Mixed greens\nCucumber\nCherry tomatoes\nRadish\nPumpkin seeds\nMint\nHoney\nMustard\nOlive oil\nLemon",
            "Wash and dry the leaves.\nSlice vegetables thinly.\nWhisk honey mustard dressing.\nToss lightly and finish with toasted seeds and mint.",
            "https://images.unsplash.com/photo-1540420773420-3366772f4999?auto=format&fit=crop&w=1200&q=85",
            true,
            adminId,
            DateTime.UtcNow.AddDays(-4));

        AddRecipeIfMissing(
            context,
            "Spiced Lentil Soup",
            "A budget-friendly soup with red lentils, toasted spices, lemon, and fresh herbs.",
            "Red lentils\nOnion\nGarlic\nCarrot\nCumin\nTurmeric\nVegetable stock\nLemon\nCoriander",
            "Cook onion, garlic, and carrot until soft.\nToast cumin and turmeric.\nAdd lentils and stock.\nSimmer until creamy, blend lightly, and finish with lemon and coriander.",
            "https://images.unsplash.com/photo-1547592166-23ac45744acd?auto=format&fit=crop&w=1200&q=85",
            true,
            adminId,
            DateTime.UtcNow.AddDays(-3));

        AddRecipeIfMissing(
            context,
            "Honey Glazed Carrots",
            "A quick side dish with roasted carrots, honey glaze, citrus, and toasted sesame.",
            "Carrots\nHoney\nButter\nOrange zest\nSesame seeds\nSalt\nPepper\nParsley",
            "Roast carrots until tender.\nWarm butter, honey, and orange zest.\nToss carrots in glaze.\nFinish with sesame seeds and parsley.",
            "https://images.unsplash.com/photo-1478145046317-39f10e56b5e9?auto=format&fit=crop&w=1200&q=85",
            true,
            adminId,
            DateTime.UtcNow.AddDays(-2));
    }

    private static void SeedTips(ApplicationDbContext context, string adminId)
    {
        AddTipIfMissing(context, "Salt Pasta Water Properly", "Season pasta water until it tastes pleasantly salty. It is the only chance to season the pasta itself before sauce touches it.", true, adminId, DateTime.UtcNow.AddDays(-12));
        AddTipIfMissing(context, "Rest Meat Before Slicing", "Let roasted meat rest so juices redistribute. A short rest gives cleaner slices and a juicier plate.", false, adminId, DateTime.UtcNow.AddDays(-11));
        AddTipIfMissing(context, "Mise en Place First", "Prepare ingredients, tools, and pans before turning on heat. It keeps cooking calm and prevents rushed mistakes.", true, adminId, DateTime.UtcNow.AddDays(-10));
        AddTipIfMissing(context, "Balance Salt Acid Fat Heat", "If a dish feels flat, adjust salt, acid, fat, or gentle heat before adding more ingredients.", false, adminId, DateTime.UtcNow.AddDays(-9));
        AddTipIfMissing(context, "Toast Spices Before Simmering", "Bloom ground spices in warm oil for 30 seconds before adding liquid. The flavor becomes deeper and rounder.", true, adminId, DateTime.UtcNow.AddDays(-8));
        AddTipIfMissing(context, "Build a Pan Sauce", "After searing meat or mushrooms, deglaze the pan with stock, reduce, and finish with a small knob of butter.", false, adminId, DateTime.UtcNow.AddDays(-7));
        AddTipIfMissing(context, "Use the Claw Grip", "Curl fingertips back and guide the knife with your knuckles. This makes chopping faster and safer.", true, adminId, DateTime.UtcNow.AddDays(-6));
        AddTipIfMissing(context, "Freeze Herbs in Oil", "Chop soft herbs, cover them with olive oil in an ice tray, and freeze for instant flavor cubes.", true, adminId, DateTime.UtcNow.AddDays(-5));
        AddTipIfMissing(context, "Let Dough Rest", "Resting dough hydrates flour and relaxes gluten. It improves texture without extra ingredients.", false, adminId, DateTime.UtcNow.AddDays(-4));
        AddTipIfMissing(context, "Taste in Layers", "Taste after each major step. Small adjustments throughout cooking are better than one large correction at the end.", true, adminId, DateTime.UtcNow.AddDays(-3));
    }

    private static void SeedSubscriptions(ApplicationDbContext context, string memberId)
    {
        if (!context.Subscriptions.Any(subscription => subscription.UserId == memberId && subscription.IsActive))
        {
            context.Subscriptions.Add(new Subscription
            {
                UserId = memberId,
                Plan = SubscriptionPlan.Monthly,
                Price = 10m,
                StartedAt = DateTime.UtcNow.AddDays(-6),
                ExpiresAt = DateTime.UtcNow.AddMonths(1),
                IsActive = true
            });
        }
    }

    private static void SeedContests(ApplicationDbContext context)
    {
        AddContestIfMissing(
            context,
            "Best Home Comfort Dish",
            "Submit a comforting family dish with a short story behind it. Judges look for flavor, plating, and clear cooking method.",
            DateTime.UtcNow.Date.AddDays(-3),
            DateTime.UtcNow.Date.AddDays(27),
            ContestStatus.Open,
            null);

        AddContestIfMissing(
            context,
            "Family Dessert Challenge",
            "Create a dessert that can serve a family table. Entries should explain texture, sweetness balance, and presentation.",
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(20),
            ContestStatus.Open,
            null);

        AddContestIfMissing(
            context,
            "Winter Soup Bowl Winner",
            "A finished seasonal contest focused on warmth, texture, and smart pantry cooking.",
            DateTime.UtcNow.Date.AddDays(-45),
            DateTime.UtcNow.Date.AddDays(-10),
            ContestStatus.WinnerAnnounced,
            "Ayesha Khan");
    }

    private static void SeedContestEntries(ApplicationDbContext context, string memberId)
    {
        var comfortContest = context.Contests.FirstOrDefault(contest => contest.Title == "Best Home Comfort Dish");
        var dessertContest = context.Contests.FirstOrDefault(contest => contest.Title == "Family Dessert Challenge");
        var soupContest = context.Contests.FirstOrDefault(contest => contest.Title == "Winter Soup Bowl Winner");

        if (comfortContest is not null)
        {
            AddContestEntryIfMissing(context, comfortContest.Id, "Sample Member", "user@jamesthewcookery.local", "Slow cooked beef pie with buttery mash, roasted carrots, and thyme gravy.", memberId, DateTime.UtcNow.AddDays(-2));
            AddContestEntryIfMissing(context, comfortContest.Id, "Hassan Ali", "hassan.cooks@example.com", "Chicken karahi pot pie using flaky pastry and a tomato-chilli base.", null, DateTime.UtcNow.AddDays(-1));
        }

        if (dessertContest is not null)
        {
            AddContestEntryIfMissing(context, dessertContest.Id, "Mariam Shah", "mariam.bakes@example.com", "Cardamom milk cake with pistachio crumb and rose whipped cream.", null, DateTime.UtcNow.AddHours(-18));
            AddContestEntryIfMissing(context, dessertContest.Id, "Daniel Brooks", "daniel.kitchen@example.com", "Dark chocolate orange tart with crisp pastry and salted cream.", null, DateTime.UtcNow.AddHours(-9));
        }

        if (soupContest is not null)
        {
            AddContestEntryIfMissing(context, soupContest.Id, "Ayesha Khan", "ayesha.homechef@example.com", "Roasted pumpkin soup with cumin butter, toasted seeds, and yogurt swirl.", null, DateTime.UtcNow.AddDays(-21));
        }
    }

    private static void SeedAnnouncements(ApplicationDbContext context)
    {
        AddAnnouncementIfMissing(context, "Welcome to James Thew Cookery", "New recipes, practical tips, and cooking contests will be published regularly.", DateTime.UtcNow.AddDays(-12));
        AddAnnouncementIfMissing(context, "June Member Collection Published", "Members can now access roast chicken, biryani, risotto, and lava cake lessons with detailed steps.", DateTime.UtcNow.AddDays(-5));
        AddAnnouncementIfMissing(context, "Comfort Dish Contest Is Open", "Submit your best comfort dish before the deadline and compete for the monthly winner announcement.", DateTime.UtcNow.AddDays(-3));
        AddAnnouncementIfMissing(context, "Free Kitchen Skills Week", "Guests can explore selected recipes and practical kitchen tips before registering as members.", DateTime.UtcNow.AddDays(-1));
    }

    private static void SeedFAQs(ApplicationDbContext context)
    {
        AddFAQIfMissing(context, "Can guests view recipes?", "Guests can view recipes and tips marked as free. Members can access the complete library.", 1);
        AddFAQIfMissing(context, "How do subscriptions work?", "The eProject supports monthly and yearly plans. The seeded sample user already has an active monthly subscription.", 2);
        AddFAQIfMissing(context, "Can users add their own recipes?", "Yes. Registered members can create, update, and delete their own recipes and tips.", 3);
        AddFAQIfMissing(context, "Who approves content?", "Admin/Owner James Thew can manage users, recipes, tips, contests, entries, announcements, feedback, and FAQs.", 4);
        AddFAQIfMissing(context, "Can guests join contests?", "Yes. Contest entries support guest participation through name and email, and members can also participate.", 5);
        AddFAQIfMissing(context, "What is members-only content?", "Members-only content is hidden behind login and subscription flow, while free content stays available for guests.", 6);
        AddFAQIfMissing(context, "Is this database driven?", "Yes. The home page, listing pages, counters, contests, testimonials, and FAQ sections are loaded from Entity Framework Core data.", 7);
        AddFAQIfMissing(context, "Which accounts are seeded?", "Admin: admin@jamesthewcookery.local / Admin@12345! and User: user@jamesthewcookery.local / User@12345!", 8);
    }

    private static void SeedFeedbacks(ApplicationDbContext context, string memberId)
    {
        AddFeedbackIfMissing(context, "Sample Member", "user@jamesthewcookery.local", "The member recipes feel detailed enough to cook from without guessing. The roast chicken lesson was clear and practical.", memberId, DateTime.UtcNow.AddDays(-7));
        AddFeedbackIfMissing(context, "Sarah Malik", "sarah.food@example.com", "I used the free pasta recipe for a family dinner and the timing tips made it easy to explain.", null, DateTime.UtcNow.AddDays(-5));
        AddFeedbackIfMissing(context, "Omar Reid", "omar.kitchen@example.com", "The contest module gives the project a real community feature, not just recipe listing pages.", null, DateTime.UtcNow.AddDays(-4));
        AddFeedbackIfMissing(context, "Nadia Patel", "nadia.cooks@example.com", "The FAQ and announcements help demonstrate admin-managed content during presentation.", null, DateTime.UtcNow.AddDays(-3));
        AddFeedbackIfMissing(context, "Ethan Cole", "ethan.homechef@example.com", "The tips are short, useful, and easy to search. It feels like a real cooking platform.", null, DateTime.UtcNow.AddDays(-2));
    }

    private static void AddRecipeIfMissing(
        ApplicationDbContext context,
        string title,
        string description,
        string ingredients,
        string instructions,
        string imageUrl,
        bool isFree,
        string authorId,
        DateTime createdAt)
    {
        if (context.Recipes.Any(recipe => recipe.Title == title))
        {
            return;
        }

        context.Recipes.Add(new Recipe
        {
            Title = title,
            Description = description,
            Ingredients = ingredients,
            Instructions = instructions,
            ImageUrl = imageUrl,
            IsFree = isFree,
            IsApproved = true,
            CreatedAt = createdAt,
            AuthorId = authorId
        });
    }

    private static void AddTipIfMissing(
        ApplicationDbContext context,
        string title,
        string content,
        bool isFree,
        string authorId,
        DateTime createdAt)
    {
        if (context.Tips.Any(tip => tip.Title == title))
        {
            return;
        }

        context.Tips.Add(new Tip
        {
            Title = title,
            Content = content,
            IsFree = isFree,
            IsApproved = true,
            CreatedAt = createdAt,
            AuthorId = authorId
        });
    }

    private static void AddContestIfMissing(
        ApplicationDbContext context,
        string title,
        string description,
        DateTime startsAt,
        DateTime endsAt,
        ContestStatus status,
        string? winnerName)
    {
        if (context.Contests.Any(contest => contest.Title == title))
        {
            return;
        }

        context.Contests.Add(new Contest
        {
            Title = title,
            Description = description,
            StartsAt = startsAt,
            EndsAt = endsAt,
            Status = status,
            WinnerName = winnerName
        });
    }

    private static void AddContestEntryIfMissing(
        ApplicationDbContext context,
        int contestId,
        string participantName,
        string participantEmail,
        string entryDescription,
        string? userId,
        DateTime submittedAt)
    {
        if (context.ContestEntries.Any(entry => entry.ContestId == contestId && entry.ParticipantEmail == participantEmail))
        {
            return;
        }

        context.ContestEntries.Add(new ContestEntry
        {
            ContestId = contestId,
            ParticipantName = participantName,
            ParticipantEmail = participantEmail,
            EntryDescription = entryDescription,
            UserId = userId,
            SubmittedAt = submittedAt
        });
    }

    private static void AddAnnouncementIfMissing(ApplicationDbContext context, string title, string message, DateTime publishedAt)
    {
        if (context.Announcements.Any(announcement => announcement.Title == title))
        {
            return;
        }

        context.Announcements.Add(new Announcement
        {
            Title = title,
            Message = message,
            PublishedAt = publishedAt,
            IsActive = true
        });
    }

    private static void AddFAQIfMissing(ApplicationDbContext context, string question, string answer, int displayOrder)
    {
        if (context.FAQs.Any(faq => faq.Question == question))
        {
            return;
        }

        context.FAQs.Add(new FAQ
        {
            Question = question,
            Answer = answer,
            DisplayOrder = displayOrder,
            IsActive = true
        });
    }

    private static void AddFeedbackIfMissing(
        ApplicationDbContext context,
        string name,
        string email,
        string message,
        string? userId,
        DateTime createdAt)
    {
        if (context.Feedbacks.Any(feedback => feedback.Email == email && feedback.Message == message))
        {
            return;
        }

        context.Feedbacks.Add(new Feedback
        {
            Name = name,
            Email = email,
            Message = message,
            UserId = userId,
            CreatedAt = createdAt
        });
    }
}
