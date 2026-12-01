using IdentityMail.Context;
using IdentityMail.Entities;
using IdentityMail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.ViewComponents
{
    public class NotificationsViewComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public NotificationsViewComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(HttpContext.User);

            var items = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                join sender in _context.Users on m.SenderId equals sender.Id
                where s.UserId == userId && !s.IsRead && !s.IsDeleted && m.SenderId != userId
                orderby m.SentDate descending
                select new NotificationItemViewModel
                {
                    MessageId = m.Id,
                    SenderName = sender.Name + " " + sender.Surname,
                    Subject = m.Subject,
                    SentDate = m.SentDate
                }
            ).Take(5).ToListAsync();

            var unreadCount = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                where s.UserId == userId && !s.IsRead && !s.IsDeleted && m.SenderId != userId
                select s
            ).CountAsync();

            var model = new NotificationsViewModel
            {
                UnreadCount = unreadCount,
                Items = items
            };

            return View(model);
        }
    }
}
