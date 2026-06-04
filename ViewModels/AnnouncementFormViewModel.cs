using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class AnnouncementFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
