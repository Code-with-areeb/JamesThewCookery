using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public enum ContestStatus
{
    Open = 1,
    Closed = 2,
    WinnerAnnounced = 3
}

public class Contest
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public DateTime StartsAt { get; set; } = DateTime.UtcNow;
    public DateTime EndsAt { get; set; } = DateTime.UtcNow.AddDays(30);
    public ContestStatus Status { get; set; } = ContestStatus.Open;

    [StringLength(150)]
    public string? WinnerName { get; set; }

    public ICollection<ContestEntry> Entries { get; set; } = new List<ContestEntry>();
}
