using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class ProfileViewModel
{
    [Required]
    [StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    [Display(Name = "Member since")]
    public DateTime CreatedAt { get; set; }
}
