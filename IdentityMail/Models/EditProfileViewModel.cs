using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Models
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string Surname { get; set; }
        public IFormFile? ProfileImage { get; set; }

    }
}
