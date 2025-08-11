using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using HModule.Models;
using Newtonsoft.Json;

namespace HModule.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeDashboardController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public EmployeeDashboardController(ApplicationDbContext context, UserManager<User> userManager) : base(context, userManager)
        {
            _userManager = userManager;
        }

        // GET: EmployeeDashboard/Index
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
                    System.Diagnostics.Debug.WriteLine($"User not found for ID: {userId}");
                    TempData["Error"] = "User not found.";
                    return View(new EmployeeDashboardViewModel());
                }

                // Get employee's active hostel assignment
                var assignment = await _context.HMAssignments
                    .Include(a => a.Hostel)
                    .FirstOrDefaultAsync(a => a.EmployeeId == userId && a.IsActive && !a.IsDeleted && !a.Hostel.IsDeleted && (a.Hostel.ContractEndDate == null || a.Hostel.ContractEndDate > today));

                // Calculate vacancies for assigned hostel
                int hostelVacancies = 0;
                if (assignment != null && assignment.Hostel != null)
                {
                    var activeAssignments = await _context.HMAssignments
                        .CountAsync(a => a.HostelId == assignment.HostelId && a.IsActive && !a.IsDeleted);
                    hostelVacancies = assignment.Hostel.TotalBeds - activeAssignments;
                    System.Diagnostics.Debug.WriteLine($"Hostel Vacancies: {hostelVacancies}, TotalBeds: {assignment.Hostel.TotalBeds}, ActiveAssignments: {activeAssignments}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"No active hostel assignment for user: {userId}");
                }

                // Convert profile picture to base64 if it exists
                string profilePictureBase64 = null;
                if (user.ProfilePicture != null && user.ProfilePicture.Length > 0)
                {
                    profilePictureBase64 = Convert.ToBase64String(user.ProfilePicture);
                }

                // Fetch all maintenance requests
                var allMaintenanceRequests = await _context.HMMaintenanceRequests
                    .Where(m => m.EmployeeId == userId && !m.IsDeleted)
                    .Select(m => new MaintenanceRequest
                    {
                        MaintenanceId = m.MaintenanceId,
                        RequestDate = m.RequestDate,
                        Description = m.Description ?? "No description",
                        ResolutionStatus = m.ResolutionStatus ?? "Pending"
                    })
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"Maintenance Requests Count: {allMaintenanceRequests.Count}, Statuses: {string.Join(", ", allMaintenanceRequests.Select(m => m.ResolutionStatus))}");

                // Fetch all notifications
                var allNotifications = await _context.HMNotifications
                    .Where(n => n.EmployeeId == userId && !n.IsDeleted)
                    .Select(n => new Notification
                    {
                        NotificationId = n.NotificationId,
                        CreatedDate = n.CreatedDate,
                        Message = n.Message ?? "No message",
                        IsRead = n.IsRead
                    })
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"Notifications Count: {allNotifications.Count}, Read/Unread: {allNotifications.Count(n => n.IsRead)}/{allNotifications.Count(n => !n.IsRead)}");

                // Prepare chart data for maintenance requests
                var maintenanceStatusCounts = allMaintenanceRequests
                    .GroupBy(m => m.ResolutionStatus)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToDictionary(g => g.Status, g => g.Count);

                var maintenanceChartData = new
                {
                    Pending = maintenanceStatusCounts.GetValueOrDefault("Pending", 0),
                    InProgress = maintenanceStatusCounts.GetValueOrDefault("In Progress", 0),
                    Completed = maintenanceStatusCounts.GetValueOrDefault("Completed", 0) + maintenanceStatusCounts.GetValueOrDefault("Resolved", 0),
                    Rejected = maintenanceStatusCounts.GetValueOrDefault("Rejected", 0)
                };

                System.Diagnostics.Debug.WriteLine($"Maintenance Chart Data: Pending={maintenanceChartData.Pending}, InProgress={maintenanceChartData.InProgress}, Completed={maintenanceChartData.Completed}, Rejected={maintenanceChartData.Rejected}");

                // Prepare chart data for notifications (last 6 months)
                var currentDate = DateTime.Today;
                var sixMonthsAgo = currentDate.AddMonths(-6);
                var monthLabels = Enumerable.Range(0, 6)
                    .Select(i => currentDate.AddMonths(-i))
                    .OrderBy(d => d)
                    .Select(d => d.ToString("MMM yyyy"))
                    .ToList();

                var monthlyUnreadData = new int[6];
                var monthlyReadData = new int[6];

                foreach (var notification in allNotifications)
                {
                    if (notification.CreatedDate >= sixMonthsAgo && notification.CreatedDate <= currentDate)
                    {
                        var monthsDiff = ((currentDate.Year - notification.CreatedDate.Year) * 12) + currentDate.Month - notification.CreatedDate.Month;
                        if (monthsDiff >= 0 && monthsDiff < 6)
                        {
                            var index = 5 - monthsDiff; // Reverse order for chronological display
                            if (notification.IsRead)
                                monthlyReadData[index]++;
                            else
                                monthlyUnreadData[index]++;
                        }
                    }
                }

                var notificationChartData = new
                {
                    Labels = monthLabels,
                    UnreadData = monthlyUnreadData,
                    ReadData = monthlyReadData
                };

                System.Diagnostics.Debug.WriteLine($"Notification Chart Data: Labels={string.Join(",", notificationChartData.Labels)}, Unread={string.Join(",", notificationChartData.UnreadData)}, Read={string.Join(",", notificationChartData.ReadData)}");

                var model = new EmployeeDashboardViewModel
                {
                    EmployeeName = user.Name ?? "Employee",
                    EmployeeId = user.UserName ?? "N/A",
                    HostelName = assignment?.Hostel?.Name ?? "Not assigned",
                    ProfilePicture = profilePictureBase64,
                    UnreadNotifications = allNotifications.Count(n => !n.IsRead),
                    PendingMaintenanceRequests = allMaintenanceRequests.Count(m => m.ResolutionStatus == "Pending" || m.ResolutionStatus == "In Progress"),
                    CompletedRequests = allMaintenanceRequests.Count(m => m.ResolutionStatus == "Completed" || m.ResolutionStatus == "Resolved"),
                    HostelVacancies = hostelVacancies,
                    AllMaintenanceRequests = allMaintenanceRequests,
                    AllNotifications = allNotifications,
                    RecentNotifications = allNotifications
                        .OrderByDescending(n => n.CreatedDate)
                        .Take(5)
                        .ToList(),
                    RecentMaintenanceRequests = allMaintenanceRequests
                        .OrderByDescending(m => m.RequestDate)
                        .Take(5)
                        .ToList(),
                    MaintenanceChartData = maintenanceChartData,
                    NotificationChartData = notificationChartData
                };

                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EmployeeDashboard Error: {ex.Message}, StackTrace: {ex.StackTrace}");
                TempData["Error"] = "An error occurred while loading the dashboard. Please try again.";
                return View(new EmployeeDashboardViewModel());
            }
        }
    }
}