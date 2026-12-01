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
    public class DraftsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;
        public DraftsController(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Drafts()
        {
            var userId = _userManager.GetUserId(User);
            var drafts = await _context.Messages
                .Where(m => m.SenderId == userId && m.IsDraft)
                .OrderByDescending(m => m.SentDate)
                .Select(m => new DraftMessageViewModel
                {
                    MessageId = m.Id,
                    Subject = m.Subject,
                    Preview = m.Body,
                    SavedDate = m.SentDate
                }).ToListAsync();

            foreach (var d in drafts)
                d.Preview = HtmlHelper.StripHtml(d.Preview);

            return View(drafts);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var userId = _userManager.GetUserId(User);

            var draft = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == id && m.SenderId == userId && m.IsDraft);

            if (draft == null)
                return NotFound();

            _context.Messages.Remove(draft);
            await _context.SaveChangesAsync();

            return Ok();
        }
        public async Task<IActionResult> SaveDraft(ComposeViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (model.MessageId > 0)
            {
                var existing = await _context.Messages
                    .FirstOrDefaultAsync(m => m.Id == model.MessageId && m.SenderId == userId && m.IsDraft);

                if (existing != null)
                {
                    existing.Subject = model.Subject;
                    existing.Body = model.Body;
                    existing.SentDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Drafts");
                }
            }

            var message = new Message
            {
                SenderId = userId,
                Subject = model.Subject,
                Body = model.Body,
                IsDraft = true,
                SentDate = DateTime.Now
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return RedirectToAction("Drafts");
        }
    }
}
