using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
 public class ContactFormModel
 {
 [Required(ErrorMessage = "Name is required")]
 [StringLength(160, ErrorMessage = "Please keep your name under 160 characters.")]
 public string Name { get; set; } = "";

 [Required(ErrorMessage = "Email is required")]
 [EmailAddress(ErrorMessage = "Invalid email address")]
 [StringLength(254)]
 public string Email { get; set; } = "";

 [RegularExpression(@"^$|^[+0-9() .-]{7,32}$", ErrorMessage = "Please enter a valid phone number.")]
 public string Phone { get; set; } = "";

 [Required(ErrorMessage = "Message is required")]
 [StringLength(4000, ErrorMessage = "Please keep your message under 4,000 characters.")]
 public string Message { get; set; } = "";

 // Bot trap; intentionally left out of the visible form.
 [StringLength(200)]
 public string Website { get; set; } = "";
 }
}