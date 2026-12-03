using System.ComponentModel.DataAnnotations;

namespace BahamasWebsite.Models;

public class ContactMessage
{
  [Required(ErrorMessage = "Please enter your name.")]
  public String Name { get; set; } = "";

  [Required(ErrorMessage = "Please enter your email.")]
  [EmailAddress(ErrorMessage = "Please enter a valid email.")]
  public String Email { get; set; } = "";

  [Required(ErrorMessage = "Please enter a message.")]
  [StringLength(1000, ErrorMessage = "Messages can be up to 1000 characters.")]
  public String Message { get; set; } = "";
}
