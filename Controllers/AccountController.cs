using BH_Admin.Filters;
using BH_Admin.Models;
using BH_Admin.Models.ViewModels;
using BH_Admin.Services;
using Microsoft.AspNetCore.Mvc;

namespace BH_Admin.Controllers
{
    public class AccountController : Controller
    {
        private readonly IBhpApiService _api;

        public AccountController(IBhpApiService api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Login()
        {
            var user = HttpContext.Session.GetUser();
            if (user != null && !string.IsNullOrWhiteSpace(user.JwtToken))
            {
                return RedirectToAction(user.DisclaimerAccepted ? "Index" : "Disclaimer",
                    user.DisclaimerAccepted ? "Admin" : "Account");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.LoginAsync(model.Email.Trim(), model.Password, ct);
            if (!result.Success || result.Data == null)
            {
                ModelState.AddModelError(string.Empty, result.RawMessage ?? "Login failed.");
                return View(model);
            }

            var data = result.Data;
            var sessionUser = new SessionUser
            {
                EmployeeId = data.EmployeeId,
                EmployeeCode = data.EmployeeCode,
                EmployeeName = data.EmployeeName,
                DepartmentName = data.DepartmentName,
                Designation = data.Designation,
                Username = data.Username,
                JwtToken = data.JwtToken,
                RoleDesc = data.RoleDesc,
                DisclaimerAccepted = false
            };

            HttpContext.Session.SetUser(sessionUser);
            TempData["Info"] = string.IsNullOrWhiteSpace(data.MsgLevel) ? null : $"Login message level: {data.MsgLevel}";
            return RedirectToAction(nameof(Disclaimer));
        }

        [HttpGet]
        public async Task<IActionResult> Disclaimer(CancellationToken ct)
        {
            var user = HttpContext.Session.GetUser();
            if (user == null)
                return RedirectToAction(nameof(Login));
            if (user.DisclaimerAccepted)
                return RedirectToAction("Index", "Admin");

            var disclaimer = await _api.GetDisclaimerAsync("SIGN-IN", ct);
            var vm = new DisclaimerViewModel
            {
                EmployeeName = user.EmployeeName,
                DisclaimerText = disclaimer.Success
                    ? (disclaimer.Data ?? string.Empty)
                    : (disclaimer.RawMessage ?? "Unable to load disclaimer.")
            };
            if (!disclaimer.Success)
                TempData["Error"] = vm.DisclaimerText;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AgreeDisclaimer()
        {
            var user = HttpContext.Session.GetUser();
            if (user == null)
                return RedirectToAction(nameof(Login));

            user.DisclaimerAccepted = true;
            HttpContext.Session.SetUser(user);
            return RedirectToAction("Index", "Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BackDisclaimer()
        {
            HttpContext.Session.ClearUser();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Same pattern as Flutter client: generate OTP, email via API, then collect OTP + new password.
            var pin = Random.Shared.Next(1000, 9999).ToString();
            var result = await _api.SendResetPinEmailAsync(model.Email.Trim(), pin, ct);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.RawMessage ?? "Unable to send reset code.");
                return View(model);
            }

            TempData["ResetEmail"] = model.Email.Trim();
            var info = result.RawMessage ?? "4-digit OTP code has been sent.";
            if (HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
                info += $" (Dev OTP: {pin})";
            TempData["Info"] = info;
            return RedirectToAction(nameof(ResetPassword), new { email = model.Email.Trim() });
        }

        [HttpGet]
        public IActionResult ResetPassword(string? email)
        {
            return View(new ResetPasswordViewModel
            {
                Email = email ?? TempData["ResetEmail"]?.ToString() ?? string.Empty
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.ResetPasswordAsync(model.Email.Trim(), model.NewPassword, model.PinCode.Trim(), ct);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.RawMessage ?? "Password reset failed.");
                return View(model);
            }

            TempData["Info"] = result.RawMessage ?? "Password Reset Success";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.ClearUser();
            return RedirectToAction(nameof(Login));
        }
    }
}
