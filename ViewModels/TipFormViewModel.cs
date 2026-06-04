using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class TipFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Free for guests")]
    public bool IsFree { get; set; } = true;

    [Display(Name = "Approved")]
    public bool IsApproved { get; set; } = true;
}
