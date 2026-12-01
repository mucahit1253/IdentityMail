using IdentityMail.Entities;
using IdentityMail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.ViewComponents
{
    public class UserInfoViewComponentPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;

        public UserInfoViewComponentPartial(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(HttpContext.User);
            var user = await _userManager.FindByIdAsync(userId);

            var model = new UserInfoViewModel
            {
                FullName = user.Name + " " + user.Surname,
                Email = user.Email,
                ProfileImage = user.ProfileImage
            };

            return View(model);
        }
    }
}
