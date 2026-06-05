using JamesThewCookery.Models;

namespace JamesThewCookery.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Recipe> FeaturedRecipes { get; set; } = new List<Recipe>();
    public IReadOnlyList<Tip> TrendingTips { get; set; } = new List<Tip>();
    public IReadOnlyList<Contest> ActiveContests { get; set; } = new List<Contest>();
    public IReadOnlyList<Announcement> Announcements { get; set; } = new List<Announcement>();
    public IReadOnlyList<Feedback> Testimonials { get; set; } = new List<Feedback>();
    public IReadOnlyList<FAQ> FAQs { get; set; } = new List<FAQ>();

    public int RecipeCount { get; set; }
    public int TipCount { get; set; }
    public int ContestCount { get; set; }
    public int MemberCount { get; set; }
    public int FeedbackCount { get; set; }
}
