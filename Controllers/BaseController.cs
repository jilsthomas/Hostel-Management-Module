using HModule.Models; // Added

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace HModule.Controllers

{

    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext _context;
        protected readonly UserManager<User> _userManager;

        public BaseController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var unreadCount = _context.HMNotifications
                    .Count(n => n.EmployeeId == userId && !n.IsRead && !n.IsDeleted);
                ViewBag.UnreadNotificationCount = unreadCount > 99 ? "99+" : unreadCount.ToString();
            }
            else
            {
                ViewBag.UnreadNotificationCount = "0";
            }
        }
    }
}
