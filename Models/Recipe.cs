using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Ingredients { get; set; } = string.Empty;

    [Required]
    public string Instructions { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsFree { get; set; } = true;
    public bool IsApproved { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [Required]
    public string AuthorId { get; set; } = string.Empty;

    public ApplicationUser? Author { get; set; }
}
