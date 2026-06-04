using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class FAQFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Question { get; set; } = string.Empty;

    [Required]
    public string Answer { get; set; } = string.Empty;

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
