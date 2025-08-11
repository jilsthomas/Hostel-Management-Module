using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using HModule.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace HModule.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null || user.IsDeleted)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, false, false);
            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "AdminDashboard");
                }
                else if (await _userManager.IsInRoleAsync(user, "Employee"))
                {
                    return RedirectToAction("Index", "EmployeeDashboard");
                }
                return RedirectToAction("Index", "FamilyEmployeeDashboard");
            }

            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        #region Password Change Functionalities

        // 1. Self-service password change (requires current password)
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Password changed successfully";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View();
        }

        // 2. Admin password reset (no current password required)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminChangePassword()
        {
            return View(new AdminChangePasswordViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminChangePassword(AdminChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.EmployeeId);
            if (user == null)
            {
                ModelState.AddModelError("", "User not found");
                return View(model);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Password for {model.EmployeeId} changed successfully";
                return RedirectToAction("Index", "AdminDashboard");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        // 3. Forgot password (public facing, requires employee ID and current password)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string employeeId, string currentPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            {
                TempData["ErrorMessage"] = "All fields are required.";
                return RedirectToAction("Login");
            }

            var user = await _userManager.FindByNameAsync(employeeId);
            if (user == null || user.IsDeleted)
            {
                TempData["ErrorMessage"] = "Invalid employee ID.";
                return RedirectToAction("Login");
            }

            // Verify current password
            var passwordValid = await _userManager.CheckPasswordAsync(user, currentPassword);
            if (!passwordValid)
            {
                TempData["ErrorMessage"] = "Current password is incorrect.";
                return RedirectToAction("Login");
            }

            // Validate new password
            if (!Regex.IsMatch(newPassword, @"^(?=.*[A-Za-z])(?=.*\d).{6,}$"))
            {
                TempData["ErrorMessage"] = "New password must be at least 6 characters and include a letter and a number.";
                return RedirectToAction("Login");
            }

            // Change password
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed successfully. Please login with your new password.";
                return RedirectToAction("Login");
            }

            TempData["ErrorMessage"] = string.Join("; ", result.Errors.Select(e => e.Description));
            return RedirectToAction("Login");
        }

        #endregion

        // Temporary action to reset admin password (remove after use)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ResetAdminPassword()
        {
            var user = await _userManager.FindByNameAsync("150000");
            if (user == null)
            {
                return Content("Admin user not found.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, "Admin@123");
            if (result.Succeeded)
            {
                return Content("Admin password reset successfully.");
            }

            return Content("Failed to reset password: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    public class LoginViewModel
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}