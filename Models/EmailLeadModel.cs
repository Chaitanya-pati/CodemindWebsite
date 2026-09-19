using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
    public class EmailLeadModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please provide consent")]
        public bool Consent { get; set; }

        public DateTimeOffset CapturedAtUtc { get; set; }
        public string Source { get; set; } = "cta-click";
        public string ConsentVersion { get; set; } = "2026-09-19";
    }
}