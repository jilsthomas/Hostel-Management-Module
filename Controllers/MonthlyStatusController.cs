using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Linq;

namespace HModule.Controllers
{
    [Authorize]
    public class MonthlyStatusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MonthlyStatusController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string hostel, string status, string monthYear)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            IQueryable<MonthlyStatus> statuses = _context.HMMonthlyStatuses
                .Include(s => s.User)
                .Include(s => s.Hostel)
                .Where(s => !s.IsDeleted);

            if (!isAdmin)
            {
                statuses = statuses.Where(s => s.EmployeeId == userId);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                statuses = statuses.Where(s => s.User.Name.ToLower().Contains(searchString) ||
                                             s.User.EmployeeId.ToLower().Contains(searchString) ||
                                             s.Hostel.Name.ToLower().Contains(searchString));
            }

            // Apply hostel filter
            if (!string.IsNullOrEmpty(hostel))
            {
                statuses = statuses.Where(s => s.Hostel.Name == hostel);
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(status))
            {
                statuses = statuses.Where(s => s.Status == status);
            }

            // Apply month-year filter
            if (!string.IsNullOrEmpty(monthYear))
            {
                statuses = statuses.Where(s => s.MonthYear == monthYear);
            }

            // Populate filter options
            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .Select(h => h.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();
            ViewBag.MonthYears = await _context.HMMonthlyStatuses
                .Where(s => !s.IsDeleted)
                .Select(s => s.MonthYear)
                .Distinct()
                .OrderByDescending(my => my)
                .ToListAsync();
            ViewBag.CurrentFilter = searchString;
            ViewBag.Hostel = hostel;
            ViewBag.Status = status;
            ViewBag.MonthYear = monthYear;

            return View(await statuses.OrderBy(s => s.User.Name).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var assignment = await _context.HMAssignments
                .Where(a => a.EmployeeId == userId && a.IsActive && !a.IsDeleted)
                .Select(a => new { a.HostelId })
                .FirstOrDefaultAsync();

            if (assignment == null)
            {
                return RedirectToAction("Index", new { message = "No active hostel assignment found." });
            }

            ViewBag.HostelId = assignment.HostelId;
            return View(new MonthlyStatus
            {
                MonthYear = DateTime.Now.ToString("yyyy-MM"),
                Status = "Active"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonthlyStatus monthlyStatus)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            // Set EmployeeId for non-admin users before validation
            if (!isAdmin)
            {
                monthlyStatus.EmployeeId = userId;
            }
            else
            {
                return RedirectToAction("Index", new { message = "Admins should use Update to modify statuses." });
            }

            // Remove EmployeeId from model validation since it's set programmatically
            ModelState.Remove("EmployeeId");

            if (!ModelState.IsValid)
            {
                ViewBag.HostelId = monthlyStatus.HostelId;
                return View(monthlyStatus);
            }

            var user = await _context.HMUsers.FindAsync(userId);
            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                ViewBag.HostelId = monthlyStatus.HostelId;
                return View(monthlyStatus);
            }

            var hostel = await _context.HMHostels.FindAsync(monthlyStatus.HostelId);
            if (hostel == null)
            {
                ModelState.AddModelError("", "Hostel not found.");
                ViewBag.HostelId = monthlyStatus.HostelId;
                return View(monthlyStatus);
            }

            var existingStatus = await _context.HMMonthlyStatuses
                .FirstOrDefaultAsync(s => s.EmployeeId == userId && s.MonthYear == monthlyStatus.MonthYear && !s.IsDeleted);
            if (existingStatus != null)
            {
                ModelState.AddModelError("", "Status already submitted for this month.");
                ViewBag.HostelId = monthlyStatus.HostelId;
                return View(monthlyStatus);
            }

            monthlyStatus.UpdatedDate = DateTime.Now;
            _context.HMMonthlyStatuses.Add(monthlyStatus);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var status = await _context.HMMonthlyStatuses
                .Include(s => s.User)
                .Include(s => s.Hostel)
                .FirstOrDefaultAsync(s => s.StatusId == id && !s.IsDeleted);

            if (status == null)
            {
                return RedirectToAction("Index", new { message = "Status not found." });
            }

            ViewBag.Users = await _context.HMUsers
                .Where(u => !u.IsDeleted)
                .Select(u => new { u.Id, Display = $"{u.Name} ({u.EmployeeId})" })
                .OrderBy(u => u.Display)
                .ToListAsync();
            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .OrderBy(h => h.Name)
                .ToListAsync();

            return View(status);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(MonthlyStatus monthlyStatus)
        {
            if (monthlyStatus.EmployeeId == null)
            {
                ModelState.AddModelError("EmployeeId", "Please select an employee.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Select(u => new { u.Id, Display = $"{u.Name} ({u.EmployeeId})" })
                    .OrderBy(u => u.Display)
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .OrderBy(h => h.Name)
                    .ToListAsync();
                return View(monthlyStatus);
            }

            var existingStatus = await _context.HMMonthlyStatuses
                .FirstOrDefaultAsync(s => s.StatusId == monthlyStatus.StatusId && !s.IsDeleted);
            if (existingStatus == null)
            {
                return RedirectToAction("Index", new { message = "Status not found." });
            }

            var user = await _context.HMUsers.FindAsync(monthlyStatus.EmployeeId);
            if (user == null)
            {
                ModelState.AddModelError("EmployeeId", "Selected employee not found.");
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Select(u => new { u.Id, Display = $"{u.Name} ({u.EmployeeId})" })
                    .OrderBy(u => u.Display)
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .OrderBy(h => h.Name)
                    .ToListAsync();
                return View(monthlyStatus);
            }

            var hostel = await _context.HMHostels.FindAsync(monthlyStatus.HostelId);
            if (hostel == null)
            {
                ModelState.AddModelError("HostelId", "Selected hostel not found.");
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Select(u => new { u.Id, Display = $"{u.Name} ({u.EmployeeId})" })
                    .OrderBy(u => u.Display)
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .OrderBy(h => h.Name)
                    .ToListAsync();
                return View(monthlyStatus);
            }

            existingStatus.EmployeeId = monthlyStatus.EmployeeId;
            existingStatus.HostelId = monthlyStatus.HostelId;
            existingStatus.MonthYear = monthlyStatus.MonthYear;
            existingStatus.Status = monthlyStatus.Status;
            existingStatus.UpdatedDate = DateTime.Now;

            _context.Update(existingStatus);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { message = "Status updated successfully." });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Overdue(string searchString, string department)
        {
            var currentMonth = DateTime.Now.ToString("yyyy-MM");
            var dayOfMonth = DateTime.Now.Day;
            if (dayOfMonth <= 10)
            {
                return View(new List<User>());
            }

            var usersWithAssignments = await _context.HMAssignments
                .Where(a => a.IsActive && !a.IsDeleted)
                .Select(a => a.EmployeeId)
                .Distinct()
                .ToListAsync();

            var submittedUserIds = await _context.HMMonthlyStatuses
                .Where(s => s.MonthYear == currentMonth && !s.IsDeleted)
                .Select(s => s.EmployeeId)
                .ToListAsync();

            var overdueUsersQuery = _context.HMUsers
                .Where(u => usersWithAssignments.Contains(u.Id) && !submittedUserIds.Contains(u.Id) && !u.IsDeleted);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                overdueUsersQuery = overdueUsersQuery.Where(u =>
                    u.Name.ToLower().Contains(searchString) ||
                    u.EmployeeId.ToLower().Contains(searchString) ||
                    u.Email.ToLower().Contains(searchString));
            }

            // Apply department filter
            if (!string.IsNullOrEmpty(department))
            {
                overdueUsersQuery = overdueUsersQuery.Where(u => u.Department == department);
            }

            var overdueUsers = await overdueUsersQuery.OrderBy(u => u.Name).ToListAsync();

            // Populate filter options
            ViewBag.Departments = await _context.HMUsers
                .Where(u => !u.IsDeleted && u.Department != null)
                .Select(u => u.Department)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();
            ViewBag.CurrentFilter = searchString;
            ViewBag.Department = department;

            return View(overdueUsers);
        }
    }
}