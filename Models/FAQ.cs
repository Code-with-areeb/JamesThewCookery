using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.Models;

public class FAQ
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Question { get; set; } = string.Empty;

    [Required]
    public string Answer { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
