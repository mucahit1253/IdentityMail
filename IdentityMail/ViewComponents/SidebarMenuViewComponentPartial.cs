using IdentityMail.Context;
using IdentityMail.Entities;
using IdentityMail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.ViewComponents
{
    public class SidebarMenuViewComponentPartial:ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public SidebarMenuViewComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(HttpContext.User);

            var model = new SidebarMenuViewModel
            {
                InboxCount = await _context.UserMessageStates
                    .CountAsync(s => s.UserId == userId && !s.IsRead && !s.IsDeleted),
                DraftCount = await _context.Messages
                    .CountAsync(m => m.SenderId == userId && m.IsDraft),
                StarredCount = await _context.UserMessageStates
                    .CountAsync(s => s.UserId == userId && s.IsStarred && !s.IsDeleted)
            };

            return View(model);
        }
    }
}
