using System.ComponentModel.DataAnnotations;

namespace JamesThewCookery.ViewModels;

public class ContestEntryFormViewModel
{
    public int ContestId { get; set; }
    public string ContestTitle { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    [Display(Name = "Participant name")]
    public string ParticipantName { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(256)]
    [Display(Name = "Participant email")]
    public string? ParticipantEmail { get; set; }

    [Required]
    [Display(Name = "Entry description")]
    public string EntryDescription { get; set; } = string.Empty;
}
