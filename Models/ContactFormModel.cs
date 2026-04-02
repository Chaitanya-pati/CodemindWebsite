using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
 public class ContactFormModel
 {
 [Required(ErrorMessage = "Name is required")] 
 public string Name { get; set; }

 [Required(ErrorMessage = "Email is required")] 
 [EmailAddress(ErrorMessage = "Invalid email address")] 
 public string Email { get; set; }

 [RegularExpression(@"^\d{10,15}$", ErrorMessage = "Phone number must be10-15 digits")] 
 public string Phone { get; set; }

 [Required(ErrorMessage = "Message is required")] 
 public string Message { get; set; }
 }
}