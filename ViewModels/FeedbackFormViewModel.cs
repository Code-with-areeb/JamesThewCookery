using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class FeedbackFormViewModel
{
    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(256)]
    public string? Email { get; set; }

    [Required]
    public string Message { get; set; } = string.Empty;
}
