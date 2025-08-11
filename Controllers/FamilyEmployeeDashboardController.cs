using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using HModule.Models;

namespace HModule.Controllers
{
    [Authorize(Roles = "FamilyEmployee")]
    public class FamilyEmployeeDashboardController : BaseController
    {
        private readonly new UserManager<User> _userManager;

        public FamilyEmployeeDashboardController(ApplicationDbContext context, UserManager<User> userManager) : base(context, userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var today = DateTime.Today;
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _context.HMUsers
                    .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

                if (user == null)
                {
                    TempData["Error"] = "User not found.";
                    return View(new FamilyEmployeeDashboardViewModel());
                }

                // Get spouse details
                string spouseName = "N/A";
                string spouseEmployeeId = user.SpouseEmployeeId ?? "N/A";
                if (!string.IsNullOrEmpty(user.SpouseEmployeeId))
                {
                    var spouse = await _context.HMUsers
                        .FirstOrDefaultAsync(u => u.EmployeeId == user.SpouseEmployeeId && !u.IsDeleted);
                    spouseName = spouse != null ? spouse.Name : "Unknown";
                }

                // Get current family hostel assignment
                var familyAssignment = await _context.FamilyHostelAssignments
                    .Include(a => a.Hostel)
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.IsActive && !a.IsDeleted && !a.Hostel.IsDeleted && (a.Hostel.ContractEndDate == null || a.Hostel.ContractEndDate > today));

                // Get past family hostel assignments
                var pastFamilyAssignments = await _context.FamilyHostelAssignments
                    .Include(a => a.Hostel)
                    .Where(a => a.UserId == userId && !a.IsActive && !a.IsDeleted && a.EndDate != null && !a.Hostel.IsDeleted)
                    .Select(a => new HModule.Models.HostelAssignmentViewModel
                    {
                        HostelName = a.Hostel.Name,
                        Type = "Family",
                        StartDate = a.StartDate,
                        EndDate = a.EndDate
                    })
                    .OrderByDescending(a => a.StartDate)
                    .Take(5)
                    .ToListAsync();

                // Get current monthly status
                var currentMonth = today.ToString("yyyy-MM");
                var monthlyStatus = await _context.FamilyMonthlyStatuses
                    .FirstOrDefaultAsync(s => s.EmployeeId == userId && s.MonthYear == currentMonth && !s.IsDeleted);

                // Get recent designation change requests
                var designationRequests = await _context.DesignationChangeRequests
                    .Where(r => r.UserId == userId && !r.IsDeleted)
                    .Select(r => new DesignationChangeRequestViewModel
                    {
                        RequestId = r.RequestId,
                        CurrentDesignation = r.CurrentDesignation,
                        RequestedDesignation = r.RequestedDesignation,
                        Status = r.Status,
                        RequestDate = r.RequestDate,
                        AdminComments = r.AdminComments
                    })
                    .OrderByDescending(r => r.RequestDate)
                    .Take(5)
                    .ToListAsync();

                // Simulate monthly status alert
                bool showMonthlyStatusAlert = today.Day > 10 && (monthlyStatus == null || monthlyStatus.Status != "Active");

                // Get recent notifications with hostel name
                var recentNotifications = await _context.FamilyNotifications
                    .Where(n => n.UserId == userId && !n.IsDeleted)
                    .OrderByDescending(n => n.CreatedDate)
                    .Take(5)
                    .ToListAsync();

                var notificationsWithHostelNames = new List<Notification>();
                foreach (var notification in recentNotifications)
                {
                    string message = notification.Message;
                    var hostelAssignment = await _context.FamilyHostelAssignments
                        .Include(a => a.Hostel)
                        .FirstOrDefaultAsync(a => notification.Message.Contains(a.HostelId.ToString()));

                    if (hostelAssignment != null && hostelAssignment.Hostel != null)
                    {
                        message = notification.Message.Replace(hostelAssignment.HostelId.ToString(), hostelAssignment.Hostel.Name);
                    }

                    notificationsWithHostelNames.Add(new Notification
                    {
                        NotificationId = notification.NotificationId,
                        EmployeeId = notification.UserId,
                        Message = message,
                        CreatedDate = notification.CreatedDate,
                        IsRead = notification.IsRead,
                        IsDeleted = notification.IsDeleted,
                        Type = "Info" // Default type, adjust if FamilyNotification has a Type property
                    });
                }

                var model = new FamilyEmployeeDashboardViewModel
                {
                    EmployeeName = user.Name ?? "Family Employee",
                    EmployeeId = user.EmployeeId ?? "N/A",
                    Designation = user.Designation ?? "N/A",
                    Department = user.Department ?? "Not assigned",
                    SpouseName = spouseName,
                    SpouseEmployeeId = spouseEmployeeId,
                    ProfilePicture = user.ProfilePicture != null ? Convert.ToBase64String(user.ProfilePicture) : null,
                    HostelName = familyAssignment != null && familyAssignment.Hostel != null ? familyAssignment.Hostel.Name : "Not assigned",
                    CurrentHostelStartDate = familyAssignment?.StartDate,
                    UnreadNotifications = await _context.FamilyNotifications
                        .CountAsync(n => n.UserId == userId && !n.IsRead && !n.IsDeleted),
                    TotalNotifications = await _context.FamilyNotifications
                        .CountAsync(n => n.UserId == userId && !n.IsDeleted),
                    ShowMonthlyStatusAlert = showMonthlyStatusAlert,
                    CurrentMonthlyStatus = monthlyStatus != null ? monthlyStatus.Status : "Not Submitted",
                    RecentNotifications = notificationsWithHostelNames,
                    PastHostelAssignments = pastFamilyAssignments,
                    RecentDesignationChangeRequests = designationRequests
                };

                ViewBag.UnreadNotificationCount = model.UnreadNotifications;

                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FamilyEmployeeDashboard Error: {ex.Message}");
                TempData["Error"] = "An error occurred while loading the dashboard. Please try again.";
                return View(new FamilyEmployeeDashboardViewModel());
            }
        }
    }
}