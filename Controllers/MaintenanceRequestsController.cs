using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HModule.Models;

namespace HModule.Controllers
{
    [Authorize]
    public class MaintenanceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MaintenanceRequests/Index
        public async Task<IActionResult> Index(string searchString, string hostel, string resolutionStatus, string issueType)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            var requests = _context.HMMaintenanceRequests
                .Include(m => m.Hostel)
                .Include(m => m.User)
                .Where(m => !m.IsDeleted);

            if (!isAdmin)
            {
                requests = requests.Where(m => m.EmployeeId == userId);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                requests = requests.Where(m => m.User.Name.ToLower().Contains(searchString) ||
                                             m.User.EmployeeId.ToLower().Contains(searchString) ||
                                             m.Hostel.Name.ToLower().Contains(searchString) ||
                                             m.IssueType.ToLower().Contains(searchString));
            }

            // Apply hostel filter
            if (!string.IsNullOrEmpty(hostel))
            {
                requests = requests.Where(m => m.Hostel.Name == hostel);
            }

            // Apply resolution status filter
            if (!string.IsNullOrEmpty(resolutionStatus))
            {
                requests = requests.Where(m => m.ResolutionStatus == resolutionStatus);
            }

            // Apply issue type filter
            if (!string.IsNullOrEmpty(issueType))
            {
                requests = requests.Where(m => m.IssueType == issueType);
            }

            // Populate filter options
            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .Select(h => h.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();
            ViewBag.IssueTypes = await _context.HMMaintenanceRequests
                .Where(m => !m.IsDeleted)
                .Select(m => m.IssueType)
                .Distinct()
                .OrderBy(type => type)
                .ToListAsync();
            ViewBag.CurrentFilter = searchString;
            ViewBag.Hostel = hostel;
            ViewBag.ResolutionStatus = resolutionStatus;
            ViewBag.IssueType = issueType;

            return View(await requests.ToListAsync());
        }

        // GET: MaintenanceRequests/Create
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var assignment = await _context.HMAssignments
                .Include(a => a.Hostel)
                .Where(a => a.EmployeeId == userId && a.IsActive && !a.IsDeleted)
                .FirstOrDefaultAsync();

            if (assignment == null)
            {
                return RedirectToAction(nameof(Index), new { message = "You are not assigned to a hostel." });
            }

            ViewBag.HostelId = assignment.HostelId;
            ViewBag.HostelName = assignment.Hostel?.Name ?? "Unknown";
            return View(new MaintenanceRequest { HostelId = assignment.HostelId });
        }

        // POST: MaintenanceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create(MaintenanceRequest maintenanceRequest)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            maintenanceRequest.EmployeeId = userId;
            maintenanceRequest.UserId = userId;
            maintenanceRequest.RequestDate = DateTime.Now;
            maintenanceRequest.ResolutionStatus = "Pending";

            ModelState.Remove("EmployeeId");
            ModelState.Remove("UserId");
            ModelState.Remove("RequestDate");
            ModelState.Remove("ResolutionStatus");

            if (!ModelState.IsValid)
            {
                var assignment = await _context.HMAssignments
                    .Include(a => a.Hostel)
                    .Where(a => a.EmployeeId == userId && a.IsActive && !a.IsDeleted)
                    .FirstOrDefaultAsync();

                ViewBag.HostelId = assignment?.HostelId ?? 0;
                ViewBag.HostelName = assignment?.Hostel?.Name ?? "Unknown";
                return View(maintenanceRequest);
            }

            _context.HMMaintenanceRequests.Add(maintenanceRequest);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: MaintenanceRequests/Action/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Action(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.HMMaintenanceRequests
                .Include(m => m.Hostel)
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.MaintenanceId == id && !m.IsDeleted);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        // POST: MaintenanceRequests/Action/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Action(int id, MaintenanceRequest maintenanceRequest)
        {
            if (id != maintenanceRequest.MaintenanceId)
            {
                return NotFound();
            }

            var existingRequest = await _context.HMMaintenanceRequests
                .FirstOrDefaultAsync(m => m.MaintenanceId == id && !m.IsDeleted);

            if (existingRequest == null)
            {
                return NotFound();
            }

            // Remove validation for read-only fields
            ModelState.Remove("EmployeeId");
            ModelState.Remove("UserId"); // Added to fix the validation error
            ModelState.Remove("IssueType");
            ModelState.Remove("Description");
            ModelState.Remove("HostelId");
            ModelState.Remove("RequestDate");

            if (ModelState.IsValid)
            {
                // Update only editable fields
                existingRequest.ResolutionStatus = maintenanceRequest.ResolutionStatus;
                existingRequest.AdminComment = maintenanceRequest.AdminComment;
                if (maintenanceRequest.ResolutionStatus == "Resolved")
                {
                    existingRequest.ResolvedDate = DateTime.Now;
                }
                else
                {
                    existingRequest.ResolvedDate = null;
                }

                _context.Update(existingRequest);

                // Create notification for employee
                var notification = new Notification
                {
                    EmployeeId = existingRequest.EmployeeId,
                    UserId = existingRequest.UserId,
                    Message = $"Maintenance request #{existingRequest.MaintenanceId} status updated to {existingRequest.ResolutionStatus}.",
                    Type = "Maintenance",
                    IsRead = false,
                    CreatedDate = DateTime.Now
                };
                _context.HMNotifications.Add(notification);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If validation fails, reload related data for display
            maintenanceRequest.Hostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == maintenanceRequest.HostelId && !h.IsDeleted);
            maintenanceRequest.User = await _context.HMUsers
                .FirstOrDefaultAsync(u => u.Id == maintenanceRequest.UserId); // Changed to UserId
            return View(maintenanceRequest);
        }
    }
}