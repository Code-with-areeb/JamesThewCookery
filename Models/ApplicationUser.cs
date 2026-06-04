using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(500)]
    public string? ProfileImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public ICollection<Tip> Tips { get; set; } = new List<Tip>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    public ICollection<ContestEntry> ContestEntries { get; set; } = new List<ContestEntry>();
}
