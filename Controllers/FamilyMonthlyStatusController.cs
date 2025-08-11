using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Linq;
using System.Collections.Generic;

namespace HModule.Controllers
{
    [Authorize]
    public class FamilyMonthlyStatusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FamilyMonthlyStatusController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string familyHostel, string status, string monthYear)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            IQueryable<FamilyMonthlyStatus> statuses = _context.FamilyMonthlyStatuses
                .Include(s => s.User)
                .Include(s => s.FamilyHostel)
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
                                             s.FamilyHostel.Name.ToLower().Contains(searchString));
            }

            // Apply family hostel filter
            if (!string.IsNullOrEmpty(familyHostel))
            {
                statuses = statuses.Where(s => s.FamilyHostel.Name == familyHostel);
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

            // Fetch the data and build the view model
            var statusList = await statuses.OrderBy(s => s.User.Name).ToListAsync();
            var viewModelList = new List<FamilyMonthlyStatusViewModel>();

            foreach (var s in statusList)
            {
                var assignment = await _context.FamilyHostelAssignments
                    .FirstOrDefaultAsync(a => a.UserId == s.EmployeeId && a.HostelId == s.FamilyHostelId && !a.IsDeleted);

                viewModelList.Add(new FamilyMonthlyStatusViewModel
                {
                    StatusId = s.StatusId,
                    EmployeeId = s.User?.EmployeeId,
                    EmployeeName = s.User?.Name,
                    FamilyHostelName = s.FamilyHostel?.Name,
                    MonthYear = s.MonthYear,
                    Status = s.Status,
                    UpdatedDate = s.UpdatedDate,
                    IsAssignmentActive = assignment != null && assignment.IsActive
                });
            }

            // Populate filter options
            ViewBag.FamilyHostels = await _context.FamilyHostels
                .Where(h => !h.IsDeleted)
                .Select(h => h.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();
            ViewBag.MonthYears = await _context.FamilyMonthlyStatuses
                .Where(s => !s.IsDeleted)
                .Select(s => s.MonthYear)
                .Distinct()
                .OrderByDescending(my => my)
                .ToListAsync();
            ViewBag.CurrentFilter = searchString;
            ViewBag.FamilyHostel = familyHostel;
            ViewBag.Status = status;
            ViewBag.MonthYear = monthYear;

            return View(viewModelList);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var assignment = await _context.FamilyHostelAssignments
                .Where(a => a.UserId == userId && a.IsActive && !a.IsDeleted)
                .Select(a => new { a.HostelId })
                .FirstOrDefaultAsync();

            if (assignment == null)
            {
                return RedirectToAction("Index", new { message = "No active family hostel assignment found." });
            }

            ViewBag.FamilyHostelId = assignment.HostelId;
            return View(new FamilyMonthlyStatus
            {
                MonthYear = DateTime.Now.ToString("yyyy-MM"),
                Status = "Active"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FamilyMonthlyStatus monthlyStatus)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            // Set EmployeeId for non-admin users before validation
            if (!isAdmin)
            {
                var user = await _context.HMUsers.FindAsync(userId);
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    ViewBag.FamilyHostelId = monthlyStatus.FamilyHostelId;
                    return View(monthlyStatus);
                }
                monthlyStatus.EmployeeId = user.Id; // Use User.Id (GUID)
            }
            else
            {
                return RedirectToAction("Index", new { message = "Admins should use Update to modify statuses." });
            }

            // Remove EmployeeId from model validation since it's set programmatically
            ModelState.Remove("EmployeeId");

            if (!ModelState.IsValid)
            {
                ViewBag.FamilyHostelId = monthlyStatus.FamilyHostelId;
                return View(monthlyStatus);
            }

            var familyHostel = await _context.FamilyHostels.FindAsync(monthlyStatus.FamilyHostelId);
            if (familyHostel == null)
            {
                ModelState.AddModelError("", "Family hostel not found.");
                ViewBag.FamilyHostelId = monthlyStatus.FamilyHostelId;
                return View(monthlyStatus);
            }

            var existingStatus = await _context.FamilyMonthlyStatuses
                .FirstOrDefaultAsync(s => s.EmployeeId == monthlyStatus.EmployeeId && s.MonthYear == monthlyStatus.MonthYear && !s.IsDeleted);
            if (existingStatus != null)
            {
                ModelState.AddModelError("", "Status already submitted for this month.");
                ViewBag.FamilyHostelId = monthlyStatus.FamilyHostelId;
                return View(monthlyStatus);
            }

            monthlyStatus.UpdatedDate = DateTime.Now;
            _context.FamilyMonthlyStatuses.Add(monthlyStatus);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var status = await _context.FamilyMonthlyStatuses
                .Include(s => s.User)
                .Include(s => s.FamilyHostel)
                .FirstOrDefaultAsync(s => s.StatusId == id && !s.IsDeleted);

            if (status == null)
            {
                return RedirectToAction("Index", new { message = "Status not found." });
            }

            if (status.Status != "Vacated")
            {
                return RedirectToAction("Index", new { message = "Only vacated statuses can be processed." });
            }

            // Update FamilyHostelAssignment
            var assignment = await _context.FamilyHostelAssignments
                .FirstOrDefaultAsync(a => a.UserId == status.EmployeeId && a.HostelId == status.FamilyHostelId && a.IsActive && !a.IsDeleted);
            if (assignment != null)
            {
                assignment.IsActive = false;
                assignment.EndDate = DateTime.Now;
                _context.Update(assignment);
            }
            else
            {
                return RedirectToAction("Index", new { message = "No active assignment found for this user and hostel." });
            }

            // Update status
            status.UpdatedDate = DateTime.Now;
            _context.Update(status);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { message = "Assignment marked as inactive and end date set successfully." });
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

            var usersWithAssignments = await _context.FamilyHostelAssignments
                .Where(a => a.IsActive && !a.IsDeleted)
                .Select(a => a.UserId)
                .Distinct()
                .ToListAsync();

            var submittedUserIds = await _context.FamilyMonthlyStatuses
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
            ViewBag.Departments = department;

            return View(overdueUsers);
        }
    }
}