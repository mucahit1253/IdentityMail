using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Models
{

    public class ResetPasswordViewModel
    {
        public string UserId { get; set; }

        [Required(ErrorMessage = "Kod gereklidir.")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Yeni şifre gereklidir.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
