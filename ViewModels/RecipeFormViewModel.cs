using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class RecipeFormViewModel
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
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Free for guests")]
    public bool IsFree { get; set; } = true;

    [Display(Name = "Approved")]
    public bool IsApproved { get; set; } = true;
}
