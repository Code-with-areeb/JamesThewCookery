using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public enum SubscriptionPlan
{
    Monthly = 1,
    Yearly = 2
}

public class Subscription
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public SubscriptionPlan Plan { get; set; }
    public decimal Price { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}
