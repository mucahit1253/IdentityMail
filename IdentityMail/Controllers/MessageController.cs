using IdentityMail.Context;
using IdentityMail.Entities;
using IdentityMail.Models;
using MailKit.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace IdentityMail.Controllers
{

    [Authorize]
    public class MessageController : Controller
    {
        private static string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", " ").Trim();
        }
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox(string searchTerm)
        {
            var userId = _userManager.GetUserId(User);
            var messages= await(
                from s in _context.UserMessageStates
                join m in _context.Messages 
                on s.MessageId equals m.Id
                join sender in _context.Users 
                on m.SenderId equals sender.Id
                where s.UserId==userId&& !s.IsDeleted && m.SenderId != userId
                && (string.IsNullOrEmpty(searchTerm)
                ||sender.Name.Contains(searchTerm)
                ||sender.Surname.Contains(searchTerm)
                || (sender.Name + " " + sender.Surname).Contains(searchTerm)
                || m.Subject.Contains(searchTerm)
                ||m.Body.Contains(searchTerm))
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
               ).ToListAsync();
            foreach (var msg in messages)
                msg.Preview = StripHtml(msg.Preview);
            ViewBag.SearchTerm = searchTerm;
            return View(messages);
        }
        [HttpGet]
        public async Task<IActionResult> Compose(int? id)
        {
            if (id == null)
                return View(new ComposeViewModel());
            var userId = _userManager.GetUserId(User);
            var draft = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == id && m.SenderId == userId && m.IsDraft);
            if (draft == null)
                return View(new ComposeViewModel());

            var model = new ComposeViewModel
            {
                MessageId = draft.Id,
                Subject = draft.Subject,
                Body = draft.Body
            };

            return View(model);

        }
        
        [HttpPost]
        public async Task<IActionResult> Compose(ComposeViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var recipient = await _userManager.FindByEmailAsync(model.RecipientEmail);
            if (recipient == null)
            {
                ModelState.AddModelError("RecipientEmail", "Bu email ile kayıtlı bir kullanıcı bulunamadı.");
                return View(model);
            }

            var senderId = _userManager.GetUserId(User);

            Message message = null;
            if (model.MessageId > 0)
            {
                message = await _context.Messages
                    .FirstOrDefaultAsync(m => m.Id == model.MessageId && m.SenderId == senderId && m.IsDraft);
            }

            if (message != null)
            {
                message.Subject = model.Subject;
                message.Body = model.Body;
                message.SentDate = DateTime.Now;
                message.IsDraft = false;
            }
            else
            {
                message = new Message
                {
                    SenderId = senderId,
                    Subject = model.Subject,
                    Body = model.Body,
                    SentDate = DateTime.Now,
                    IsDraft = false
                };
                _context.Messages.Add(message);
            }
            await _context.SaveChangesAsync();

            
            _context.MessageRecipients.Add(new MessageRecipient { MessageId = message.Id, RecipientId = recipient.Id, Type = RecipientType.To });
            _context.UserMessageStates.Add(new UserMessageState { MessageId = message.Id, UserId = recipient.Id, IsRead = false, IsStarred = false, IsDeleted = false });

            
            _context.UserMessageStates.Add(new UserMessageState { MessageId = message.Id, UserId = senderId, IsRead = true, IsStarred = false, IsDeleted = false });

            
            if (!string.IsNullOrWhiteSpace(model.CcEmail))
            {
                var ccEmails = model.CcEmail.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var ccEmail in ccEmails)
                {
                    var ccUser = await _userManager.FindByEmailAsync(ccEmail);
                    if (ccUser == null) continue;

                    _context.MessageRecipients.Add(new MessageRecipient { MessageId = message.Id, RecipientId = ccUser.Id, Type = RecipientType.Cc });
                    _context.UserMessageStates.Add(new UserMessageState { MessageId = message.Id, UserId = ccUser.Id, IsRead = false, IsStarred = false, IsDeleted = false });
                }
            }

            
            if (!string.IsNullOrWhiteSpace(model.BccEmail))
            {
                var bccEmails = model.BccEmail.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var bccEmail in bccEmails)
                {
                    var bccUser = await _userManager.FindByEmailAsync(bccEmail);
                    if (bccUser == null) continue;

                    _context.MessageRecipients.Add(new MessageRecipient { MessageId = message.Id, RecipientId = bccUser.Id, Type = RecipientType.Bcc });
                    _context.UserMessageStates.Add(new UserMessageState { MessageId = message.Id, UserId = bccUser.Id, IsRead = false, IsStarred = false, IsDeleted = false });
                }
            }

            
            if (model.Label.HasValue)
            {
                _context.MessageLabels.Add(new MessageLabel { MessageId = message.Id, UserId = senderId, Label = model.Label.Value });
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Mesajınız başarıyla gönderildi.";
            return RedirectToAction("Inbox");
        }
        public async Task<IActionResult> Detail(int id)
        {
            var userId = _userManager.GetUserId(User);

            var state = await _context.UserMessageStates
                .FirstOrDefaultAsync(p => p.MessageId == id && p.UserId == userId);
            if (state == null)
                return RedirectToAction("Inbox");
            var message = await _context.Messages
                .Include(p => p.Sender)
                .FirstOrDefaultAsync(p => p.Id == state.MessageId);
            var label = await _context.MessageLabels
                  .FirstOrDefaultAsync(l => l.MessageId == id && l.UserId == userId);
            if (!state.IsRead)
            {
                state.IsRead = true;
                await _context.SaveChangesAsync();
            }
            var detailMessage = new DetailViewModel
            {
                MessageId = message.Id,
                SenderEmail = message.Sender.Email,
                SenderName = message.Sender.Name + " " + message.Sender.Surname,
                Subject = message.Subject,
                Body = message.Body,
                SentDate = message.SentDate,
                IsStarred = state.IsStarred,
                CurrentLabel = label?.Label
            };
            return View(detailMessage);
        }
        public async Task<IActionResult> Starred()
        {
            var userId = _userManager.GetUserId(User);
            var messages = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                join sender in _context.Users on m.SenderId equals sender.Id
                where s.UserId == userId && s.IsStarred && !s.IsDeleted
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
            ).ToListAsync();

            foreach (var msg in messages)
                msg.Preview = StripHtml(msg.Preview);

            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStar(int id)
        {
            var userId = _userManager.GetUserId(User);
            var state = await _context.UserMessageStates
                .FirstOrDefaultAsync(s => s.MessageId == id && s.UserId == userId);
            if (state == null)
                return RedirectToAction("Inbox");
            state.IsStarred = !state.IsStarred;
            await _context.SaveChangesAsync();
            return RedirectToAction("Detail", new { id = id });
        }
        [HttpGet]
        public async Task<IActionResult> Sent(string searchTerm)
        {
            var userId = _userManager.GetUserId(User);

            var senderMessage = await _context.Messages
                .Where(p => p.SenderId == userId && !p.IsDraft)
                .ToListAsync();
            var messages = await (
                from m in _context.Messages
                where m.SenderId == userId && !m.IsDraft
                join mr in _context.MessageRecipients
                on m.Id equals mr.MessageId
                join recipient in _context.Users
                on mr.RecipientId equals recipient.Id
                where string.IsNullOrEmpty(searchTerm)
                   || recipient.Name.Contains(searchTerm)
                   || recipient.Surname.Contains(searchTerm)
                   || (recipient.Name + " " + recipient.Surname).Contains(searchTerm)
                   || m.Subject.Contains(searchTerm)
                   || m.Body.Contains(searchTerm)
                orderby m.SentDate descending
                select new SentMessageViewModel
                {
                    MessageId = m.Id,
                    RecipientName = recipient.Name + " " + recipient.Surname,
                    Subject = m.Subject,
                    SentDate = m.SentDate,
                    Preview = m.Body

                }).ToListAsync();

            foreach (var msg in messages)
                msg.Preview = StripHtml(msg.Preview);

            return View(messages);

        }
        [HttpPost]
        public async Task<IActionResult> ToggleDelete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var delete = await _context.UserMessageStates
                .FirstOrDefaultAsync(s => s.MessageId == id && s.UserId == userId);
            if (delete == null)
                return RedirectToAction("Inbox");
            delete.IsDeleted = !delete.IsDeleted;
            await _context.SaveChangesAsync();
            return RedirectToAction("Inbox");
        }
        public async Task<IActionResult> Trash()
        {
            var userId = _userManager.GetUserId(User);

            var messages = await (
                from s in _context.UserMessageStates
                join m in _context.Messages on s.MessageId equals m.Id
                join sender in _context.Users on m.SenderId equals sender.Id
                where s.UserId == userId && s.IsDeleted
                orderby m.SentDate descending
                select new TrashMessageViewModel
                {
                    MessageId = m.Id,
                    SenderName = sender.Name + " " + sender.Surname,
                    Subject = m.Subject,
                    Preview = m.Body,
                    SentDate = m.SentDate
                }
            ).ToListAsync();

            foreach (var msg in messages)
                msg.Preview = StripHtml(msg.Preview);

            return View(messages);
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var userId = _userManager.GetUserId(User);

            var state = await _context.UserMessageStates
                .FirstOrDefaultAsync(s => s.MessageId == id && s.UserId == userId);

            if (state == null)
                return RedirectToAction("Trash");

            state.IsDeleted = false;
            await _context.SaveChangesAsync();

            return RedirectToAction("Trash");
        }
        [HttpPost]
        public async Task<IActionResult> DeletePermanent(int id)
        {
            var userId = _userManager.GetUserId(User);

            var state = await _context.UserMessageStates
                .FirstOrDefaultAsync(s => s.MessageId == id && s.UserId == userId);

            if (state == null)
                return RedirectToAction("Trash");

            _context.UserMessageStates.Remove(state);
            await _context.SaveChangesAsync();

            return RedirectToAction("Trash");
        }
        [HttpPost]
        public async Task<IActionResult> MarkRead(List<int> selectedIds)
        {
            var userId = _userManager.GetUserId(User);

            var states = await _context.UserMessageStates
                .Where(s => s.UserId == userId && selectedIds.Contains(s.MessageId))
                .ToListAsync();

            foreach (var s in states)
                s.IsRead = true;

            await _context.SaveChangesAsync();
            return RedirectToAction("Inbox");
        }

        [HttpPost]
        public async Task<IActionResult> MarkUnread(List<int> selectedIds)
        {
            var userId = _userManager.GetUserId(User);

            var states = await _context.UserMessageStates
                .Where(s => s.UserId == userId && selectedIds.Contains(s.MessageId))
                .ToListAsync();

            foreach (var s in states)
                s.IsRead = false;

            await _context.SaveChangesAsync();
            return RedirectToAction("Inbox");
        }

        [HttpPost]
        public async Task<IActionResult> BulkDelete(List<int> selectedIds)
        {
            var userId = _userManager.GetUserId(User);

            var states = await _context.UserMessageStates
                .Where(s => s.UserId == userId && selectedIds.Contains(s.MessageId))
                .ToListAsync();

            foreach (var s in states)
                s.IsDeleted = true;

            await _context.SaveChangesAsync();
            return RedirectToAction("Inbox");
        }
        
        [HttpGet]
        public async Task<IActionResult> Label(LabelType name)
        {
            var userId = _userManager.GetUserId(User);

            var messages = await (
                from l in _context.MessageLabels
                join m in _context.Messages on l.MessageId equals m.Id
                join s in _context.UserMessageStates on m.Id equals s.MessageId
                join sender in _context.Users on m.SenderId equals sender.Id
                where l.UserId == userId && l.Label == name && s.UserId == userId && !s.IsDeleted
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
            ).ToListAsync();

            foreach (var msg in messages)
                msg.Preview = StripHtml(msg.Preview);
            ViewBag.LabelName = name;
            return View(messages);
        }
        [HttpPost]
        public async Task<IActionResult> AssignLabel(int messageId, LabelType CurrentLabel)
        {
            var userId = _userManager.GetUserId(User);

            var existing = await _context.MessageLabels
                .FirstOrDefaultAsync(l => l.MessageId == messageId && l.UserId == userId);

            if (existing != null)
            {
                existing.Label = CurrentLabel;
            }
            else
            {
                _context.MessageLabels.Add(new MessageLabel
                {
                    MessageId = messageId,
                    UserId = userId,
                    Label = CurrentLabel
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Detail", new { id = messageId });
        }
        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var userId = _userManager.GetUserId(User);
            var state = await _context.UserMessageStates
                .FirstOrDefaultAsync(s => s.MessageId == id && s.UserId == userId);
            if (state == null) return RedirectToAction("Inbox");

            var message = await _context.Messages.Include(m => m.Sender).FirstOrDefaultAsync(m => m.Id == id);
            if (message == null) return RedirectToAction("Inbox");

            var model = new ComposeViewModel
            {
                RecipientEmail = message.Sender.Email,
                Subject = message.Subject.StartsWith("Re: ") ? message.Subject : "Re: " + message.Subject,
                Body = $"<br/><br/><hr/><p><strong>{message.Sender.Name} {message.Sender.Surname}</strong> yazdı:</p><blockquote>{message.Body}</blockquote>"
            };
            return View("Compose", model);
        }

        [HttpGet]
        public async Task<IActionResult> Forward(int id)
        {
            var userId = _userManager.GetUserId(User);
            var state = await _context.UserMessageStates
                .FirstOrDefaultAsync(s => s.MessageId == id && s.UserId == userId);
            if (state == null) return RedirectToAction("Inbox");

            var message = await _context.Messages.Include(m => m.Sender).FirstOrDefaultAsync(m => m.Id == id);
            if (message == null) return RedirectToAction("Inbox");

            var model = new ComposeViewModel
            {
                RecipientEmail = "",
                Subject = message.Subject.StartsWith("Fwd: ") ? message.Subject : "Fwd: " + message.Subject,
                Body = $"<br/><br/><hr/><p><strong>İletilen Mesaj</strong></p>" +
                       $"<p>Kimden: {message.Sender.Name} {message.Sender.Surname} ({message.Sender.Email})</p>" +
                       $"<p>Konu: {message.Subject}</p><blockquote>{message.Body}</blockquote>"
            };
            return View("Compose", model);
        }
        public IActionResult Test401() => StatusCode(401);
        public IActionResult Test403() => StatusCode(403);
        public IActionResult Test500() => StatusCode(500);
    }
}
