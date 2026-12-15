using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models;

public class JobApplication
{
    public int JobId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [StringLength(1000)]
    [Display(Name = "Cover letter")]
    public string? CoverLetter { get; set; }

    public DateTime SubmittedOn { get; set; }
}
