using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HModule.Models; // Added


namespace HModule.Controllers
{
    [Authorize]
    public class NotificationsController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public NotificationsController(ApplicationDbContext context, UserManager<User> userManager)
            : base(context, userManager)
        {
            _userManager = userManager;
        }

        // GET: Notifications/Index
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Fetch unread notifications
            var unreadNotifications = await _context.HMNotifications
                .Where(n => n.EmployeeId == userId && !n.IsRead && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();

            // Fetch read notifications
            var readNotifications = await _context.HMNotifications
                .Where(n => n.EmployeeId == userId && n.IsRead && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();

            // Pass both lists to the view
            var model = new NotificationViewModel
            {
                UnreadNotifications = unreadNotifications,
                ReadNotifications = readNotifications
            };

            return View(model);
        }

        // POST: Notifications/MarkAsRead/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notification = await _context.HMNotifications
                .FirstOrDefaultAsync(n => n.NotificationId == id && n.EmployeeId == userId && !n.IsDeleted);

            if (notification == null)
            {
                return NotFound();
            }

            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

    public class NotificationViewModel
    {
        public List<Notification> UnreadNotifications { get; set; } = new List<Notification>();
        public List<Notification> ReadNotifications { get; set; } = new List<Notification>();
    }
}