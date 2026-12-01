using IdentityMail.Context;
using IdentityMail.Entities;
using IdentityMail.Models;
using IdentityMail.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;
        private readonly IEmailSender _emailSender;
        private readonly IRazorViewToStringRenderer _razorRenderer;

        public RegisterController(UserManager<AppUser> userManager, EmailContext context, IEmailSender emailSender, IRazorViewToStringRenderer razorRenderer)
        {
            _userManager = userManager;
            _context = context;
            _emailSender = emailSender;
            _razorRenderer = razorRenderer;
        }
        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp(RegisterViewModel model)
        {
            if(!ModelState.IsValid)
            return View(model);
            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                Name = model.Name,
                Surname = model.Surname,
                ProfileImage = ""

            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }
            var code = new Random().Next(100000, 999999).ToString();

            var verification = new EmailVerificationCode
            {
                UserId = user.Id,
                Code = code,
                CreatedDate = DateTime.Now,
                ExpiryDate = DateTime.Now.AddMinutes(3),
                IsUsed = false
            };
            _context.EmailVerificationCodes.Add(verification);
            await _context.SaveChangesAsync();
            var emailBody = await _razorRenderer.RenderViewToStringAsync("EmailTemplates/VerificationCode", code);

            await _emailSender.SendEmailAsync(user.Email, "Email Doğrulama Kodu", emailBody);

            TempData["UserId"] = user.Id;
            return RedirectToAction("VerifyCode", "Account");
        }
    }
}
