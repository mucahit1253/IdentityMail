using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email gereklidir.")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
