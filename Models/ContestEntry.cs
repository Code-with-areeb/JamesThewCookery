using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public class ContestEntry
{
    public int Id { get; set; }

    public int ContestId { get; set; }
    public Contest? Contest { get; set; }

    [Required]
    [StringLength(120)]
    public string ParticipantName { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(256)]
    public string? ParticipantEmail { get; set; }

    [Required]
    public string EntryDescription { get; set; } = string.Empty;

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
}
