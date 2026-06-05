using JamesThewCookery.Models;

namespace JamesThewCookery.ViewModels;

public class AdminDashboardViewModel
{
    public int UserCount { get; set; }
    public int ActiveUserCount { get; set; }
    public int RecipeCount { get; set; }
    public int FreeRecipeCount { get; set; }
    public int MemberRecipeCount { get; set; }
    public int HiddenRecipeCount { get; set; }
    public int TipCount { get; set; }
    public int FreeTipCount { get; set; }
    public int MemberTipCount { get; set; }
    public int ContestCount { get; set; }
    public int OpenContestCount { get; set; }
    public int ContestEntryCount { get; set; }
    public int AnnouncementCount { get; set; }
    public int FeedbackCount { get; set; }
    public int FAQCount { get; set; }

    public IReadOnlyList<Recipe> RecentRecipes { get; set; } = new List<Recipe>();
    public IReadOnlyList<Tip> RecentTips { get; set; } = new List<Tip>();
    public IReadOnlyList<Contest> RecentContests { get; set; } = new List<Contest>();
    public IReadOnlyList<Feedback> RecentFeedback { get; set; } = new List<Feedback>();
}
