using System.ComponentModel.DataAnnotations;

namespace Website.Models;

public sealed class LogisticsLeadRequest
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(160, ErrorMessage = "Please keep your name under 160 characters.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your work email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(254)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone or WhatsApp number.")]
    [RegularExpression(@"^[+0-9() .-]{7,32}$", ErrorMessage = "Please enter a valid phone number.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please enter your company name.")]
    [StringLength(180)]
    public string CompanyName { get; set; } = "";

    [Required(ErrorMessage = "Please choose your company type.")]
    [RegularExpression(@"^(Freight Forwarder|3PL|Cold-Chain|Other)$", ErrorMessage = "Please choose a company type from the list.")]
    public string CompanyType { get; set; } = "";

    [Required(ErrorMessage = "Please choose what you are interested in.")]
    [RegularExpression(@"^(A personalized demo|A custom quote|Just exploring)$", ErrorMessage = "Please choose an option from the list.")]
    public string Interest { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Please keep your challenge under 2,000 characters.")]
    public string Challenge { get; set; } = "";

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