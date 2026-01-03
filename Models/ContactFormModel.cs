using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
 public class ContactFormModel
 {
 [Required]
 public string Name { get; set; }
 [Required, EmailAddress]
 public string Email { get; set; }
 public string Phone { get; set; }
 public string Message { get; set; }
 }
}