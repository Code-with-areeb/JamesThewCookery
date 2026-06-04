using System.ComponentModel.DataAnnotations;
using JamesThewCookery.Models;

namespace JamesThewCookery.ViewModels;

public class ContestFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Start date")]
    public DateTime StartsAt { get; set; } = DateTime.Today;

    [Display(Name = "End date")]
    public DateTime EndsAt { get; set; } = DateTime.Today.AddDays(30);

    public ContestStatus Status { get; set; } = ContestStatus.Open;

    [StringLength(150)]
    [Display(Name = "Winner name")]
    public string? WinnerName { get; set; }
}
