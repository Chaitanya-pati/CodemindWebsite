using System.ComponentModel.DataAnnotations;

namespace Website.Models;

public sealed class HomeCareLeadRequest
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(160)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your work email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(254)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your company name.")]
    [StringLength(180)]
    public string CompanyName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your job title.")]
    [StringLength(120)]
    public string JobTitle { get; set; } = "";

    [Required(ErrorMessage = "Please enter your country.")]
    [StringLength(120)]
    public string Country { get; set; } = "";

    [Required(ErrorMessage = "Please choose your agency type.")]
    [RegularExpression(
        @"^(Home Care Agency|Senior Care|Private Duty Care|Caregiver Staffing|Assisted Living|Other)$",
        ErrorMessage = "Please choose an agency type from the list.")]
    public string AgencyType { get; set; } = "";

    [Required(ErrorMessage = "Please choose the number of caregivers.")]
    [RegularExpression(
        @"^(1–25|26–50|51–100|101–250|250\+)$",
        ErrorMessage = "Please choose a caregiver range from the list.")]
    public string CaregiverCount { get; set; } = "";

    [Required(ErrorMessage = "Please choose your main challenge.")]
    [RegularExpression(
        @"^(Scheduling|Caregiver Management|Attendance|Client Management|Visit Management|Billing|Family Communication|Reporting|Complete Platform|Other)$",
        ErrorMessage = "Please choose a challenge from the list.")]
    public string MainChallenge { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Please keep your message under 2,000 characters.")]
    public string Message { get; set; } = "";

    [StringLength(300)]
    public string UtmSource { get; set; } = "";

    [StringLength(300)]
    public string UtmMedium { get; set; } = "";

    [StringLength(300)]
    public string UtmCampaign { get; set; } = "";

    [Required(ErrorMessage = "Please refresh the page and try again.")]
    [StringLength(2048)]
    public string PageUrl { get; set; } = "";

    // Bot trap; intentionally left out of the visible form.
    public string Website { get; set; } = "";
}
