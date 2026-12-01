using IdentityMail.Context;
using IdentityMail.Entities;
using IdentityMail.Helpers;
using IdentityMail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;

        public DashboardController(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);

            var unreadCount = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                where s.UserId == userId && !s.IsRead && !s.IsDeleted && m.SenderId != userId
                select s
            ).CountAsync();

            var starredCount = await _context.UserMessageStates
                .CountAsync(s => s.UserId == userId && s.IsStarred && !s.IsDeleted);

            var draftCount = await _context.Messages
                .CountAsync(m => m.SenderId == userId && m.IsDraft);

            var totalInboxCount = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                where s.UserId == userId && !s.IsDeleted && m.SenderId != userId
                select s
            ).CountAsync();

            var sentCount = await _context.Messages
                .CountAsync(m => m.SenderId == userId && !m.IsDraft);

            var trashCount = await _context.UserMessageStates
                .CountAsync(s => s.UserId == userId && s.IsDeleted);

            var recentMessages = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                join sender in _context.Users on m.SenderId equals sender.Id
                where s.UserId == userId && !s.IsDeleted && m.SenderId != userId
                orderby m.SentDate descending
                select new InboxMessageViewModel
                {
                    MessageId = m.Id,
                    SenderName = sender.Name + " " + sender.Surname,
                    SenderInitials = sender.Name.Substring(0, 1) + sender.Surname.Substring(0, 1),
                    AvatarClass = "avatar-sage",
                    Subject = m.Subject,
                    Preview = m.Body,
                    SentDate = m.SentDate,
                    IsRead = s.IsRead,
                    IsStarred = s.IsStarred
                }
            ).Take(5).ToListAsync();
            foreach (var msg in recentMessages)
                msg.Preview = HtmlHelper.StripHtml(msg.Preview);

            var sevenDaysAgo = DateTime.Today.AddDays(-6);

            var sentPerDay = await _context.Messages
                .Where(m => m.SenderId == userId && !m.IsDraft && m.SentDate.Date >= sevenDaysAgo)
                .GroupBy(m => m.SentDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var receivedPerDay = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                where s.UserId == userId && m.SenderId != userId && m.SentDate.Date >= sevenDaysAgo
                group m by m.SentDate.Date into g
                select new { Date = g.Key, Count = g.Count() }
            ).ToListAsync();

            var chartLabels = new List<string>();
            var chartCounts = new List<int>();

            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Today.AddDays(-i);
                var sent = sentPerDay.FirstOrDefault(x => x.Date == day)?.Count ?? 0;
                var received = receivedPerDay.FirstOrDefault(x => x.Date == day)?.Count ?? 0;
                chartLabels.Add(day.ToString("dd MMM"));
                chartCounts.Add(sent + received);
            }

            var model = new DashboardViewModel
            {
                UnreadCount = unreadCount,
                StarredCount = starredCount,
                DraftCount = draftCount,
                TotalInboxCount = totalInboxCount,
                SentCount = sentCount,
                TrashCount = trashCount,
                RecentMessages = recentMessages,
                ChartLabels = chartLabels,
                ChartCounts = chartCounts
            };

            return View(model);
        }
    }
}
