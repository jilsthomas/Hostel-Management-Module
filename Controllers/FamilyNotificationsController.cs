using HModule;
using HModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HModule.Controllers
{
    [Authorize(Roles = "FamilyEmployee,Admin")]
    public class FamilyNotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public FamilyNotificationsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index", "EmployeeDashboard");
            }

            var notifications = await _context.FamilyNotifications
                .Where(n => n.UserId == user.Id && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();

            ViewBag.UnreadNotificationCount = notifications.Count(n => !n.IsRead);
            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await _context.FamilyNotifications
                .FirstOrDefaultAsync(n => n.NotificationId == id && !n.IsDeleted);

            if (notification == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Notification not found." });
                }
                TempData["ErrorMessage"] = "Notification not found.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || notification.UserId != user.Id)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Unauthorized." });
                }
                TempData["ErrorMessage"] = "Unauthorized.";
                return RedirectToAction("Index");
            }

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            // Redirect to the referrer or notifications index
            var referrer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referrer) && referrer.Contains("FamilyEmployeeDashboard"))
            {
                return RedirectToAction("Index", "FamilyEmployeeDashboard");
            }
            return RedirectToAction("Index");
        }
    }
}