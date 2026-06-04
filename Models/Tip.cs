using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public class Tip
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsFree { get; set; } = true;
    public bool IsApproved { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [Required]
    public string AuthorId { get; set; } = string.Empty;

    public ApplicationUser? Author { get; set; }
}
