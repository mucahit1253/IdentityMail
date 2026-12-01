using Microsoft.AspNetCore.Identity;

namespace IdentityMail.Entities
{
    public class AppUser:IdentityUser
    {
        public string Name  { get; set; }
        public string Surname { get; set; }
        public string ProfileImage { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
