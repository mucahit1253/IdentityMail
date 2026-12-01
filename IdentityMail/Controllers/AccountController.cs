using IdentityMail.Context;
using IdentityMail.Entities;
using IdentityMail.Models;
using IdentityMail.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;
        private readonly IEmailSender _emailSender;
        private readonly IRazorViewToStringRenderer _razorRenderer;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(UserManager<AppUser> userManager, EmailContext context, IEmailSender emailSender, IRazorViewToStringRenderer razorRenderer, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _context = context;
            _emailSender = emailSender;
            _razorRenderer = razorRenderer;
            _signInManager = signInManager;
        }
        
        [HttpGet]
        public async Task<IActionResult> VerifyCode()
        {
            var userId = TempData["UserId"]?.ToString();
            TempData.Keep("UserId");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Index", "Register");

            var latestCode = await _context.EmailVerificationCodes
                .Where(v => v.UserId == userId && !v.IsUsed)
                .OrderByDescending(v => v.CreatedDate)
                .FirstOrDefaultAsync();

            var remaining = latestCode != null
                ? Math.Max(0, (int)(latestCode.ExpiryDate - DateTime.Now).TotalSeconds)
                : 0;

            ViewBag.RemainingSeconds = remaining;

            var model = new VerifyCodeViewModel { UserId = userId };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            var verification = await _context.EmailVerificationCodes
                .Where(p => p.UserId == model.UserId && p.Code == model.Code && !p.IsUsed)
                .OrderByDescending(p => p.CreatedDate)
                .FirstOrDefaultAsync();
            if (verification == null)
            {
                ModelState.AddModelError("", "Girdiğiniz kod hatalı.");
                TempData["UserId"] = model.UserId;
                return View(model);
            }
            if (verification.ExpiryDate < DateTime.Now)
            {
                ModelState.AddModelError("", "Kodun süresi doldu, yeniden gönder.");
                TempData["UserId"] = model.UserId;
                return View(model);
            }
            verification.IsUsed = true;

            var user = await _userManager.FindByIdAsync(model.UserId);
            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Login");


        }
        [HttpGet]
        public async Task<IActionResult> ResendCode()
        {
            var userId = TempData["UserId"]?.ToString();
            TempData.Keep("UserId");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Index", "Register");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return RedirectToAction("Index", "Register");

            
            var oldCodes = await _context.EmailVerificationCodes
                .Where(v => v.UserId == userId && !v.IsUsed)
                .ToListAsync();

            foreach (var old in oldCodes)
                old.IsUsed = true;

            var code = new Random().Next(100000, 999999).ToString();

            var verification = new EmailVerificationCode
            {
                UserId = userId,
                Code = code,
                CreatedDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddMinutes(3),
                IsUsed = false
            };
            _context.EmailVerificationCodes.Add(verification);
            await _context.SaveChangesAsync();

            var emailBody = await _razorRenderer.RenderViewToStringAsync("EmailTemplates/VerificationCode", code);
            await _emailSender.SendEmailAsync(user.Email, "Email Doğrulama Kodu", emailBody);

            TempData["UserId"] = userId;
            return RedirectToAction("VerifyCode");
        }
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Login");
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Bu email ile kayıtlı bir kullanıcı bulunamadı.");
                return View(model);
            }

            var code = new Random().Next(100000, 999999).ToString();

            var reset = new PasswordResetCode
            {
                UserId = user.Id,
                Code = code,
                CreatedDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddMinutes(3),
                IsUsed = false
            };
            _context.PasswordResetCodes.Add(reset);
            await _context.SaveChangesAsync();

            var emailBody = await _razorRenderer.RenderViewToStringAsync("EmailTemplates/PasswordResetCode", code);
            await _emailSender.SendEmailAsync(user.Email, "Şifre Sıfırlama Kodu", emailBody);

            TempData["UserId"] = user.Id;
            return RedirectToAction("ResetPassword");
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            var userId = TempData["UserId"]?.ToString();
            TempData.Keep("UserId");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("ForgotPassword");

            var model = new ResetPasswordViewModel { UserId = userId };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var verification = await _context.PasswordResetCodes
                .Where(p => p.UserId == model.UserId && p.Code == model.Code && !p.IsUsed)
                .OrderByDescending(p => p.CreatedDate)
                .FirstOrDefaultAsync();

            if (verification == null)
            {
                ModelState.AddModelError("", "Girdiğiniz kod hatalı.");
                return View(model);
            }
            if (verification.ExpiryDate < DateTime.Now)
            {
                ModelState.AddModelError("", "Kodun süresi doldu, yeniden deneyin.");
                return View(model);
            }

            verification.IsUsed = true;

            var user = await _userManager.FindByIdAsync(model.UserId);
            await _userManager.RemovePasswordAsync(user);
            await _userManager.AddPasswordAsync(user, model.NewPassword);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Login");
        }
    }
}
