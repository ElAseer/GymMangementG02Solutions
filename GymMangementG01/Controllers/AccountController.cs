using GymMangement.Entities.Identity;
using GymMangement.MailHelpers;
using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.AccountViewModels;
using MailKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymMangement.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly Services.Interfaces.IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager ,
            Services.Interfaces.IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }

        #region Login  Logout

        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                //check password hash + Create Cookie
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked. Try again later");
                    return View(model);
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid email or password");
            return View(model);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();//remove cookie

            return RedirectToAction(nameof(Login));
        }
        #endregion


        #region Forget Passward
        [HttpGet, AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                // Valid for 2 Hours
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                //https://localhost:8080/Account/ResetPassword?email=ahssss@gmail.com&token=asdasdasdasdasdsadsad
                var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token }, Request.Scheme);

                await _mailService.SendEmail(new GymMangement.MailHelpers.Email
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailTemplates.ResetPassowrd(user.FirstName, resetLink!)
                });
            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet ,AllowAnonymous]
        public IActionResult CheckYourInbox()
        {
            return View();
        }


        [HttpGet, AllowAnonymous]
        public IActionResult ResetPassword(string email, string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }


        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null) return RedirectToAction(nameof(Login));

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed - please log in";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }
        #endregion

    }
}
