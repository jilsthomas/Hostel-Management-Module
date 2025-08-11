using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using HModule.Models;
using System.Collections.Generic;

namespace HModule.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : BaseController
    {
        private readonly UserManager<User> _userManager;

        public AdminDashboardController(ApplicationDbContext context, UserManager<User> userManager)
            : base(context, userManager)
        {
            _userManager = userManager;
        }

        // GET: AdminDashboard/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var today = DateTime.Today;
                var currentYear = today.Year;
                var currentMonth = today.Month;

                // Get current user
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _context.HMUsers
                    .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

                // Get employee count
                var employeeUsers = await _userManager.GetUsersInRoleAsync("Employee");
                var employeeCount = employeeUsers?.Count ?? 0;

                // Fetch active hostels
                var activeHostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted && h.IsActive && (h.ContractEndDate == null || h.ContractEndDate > today))
                    .ToListAsync();

                // Calculate total vacancies and occupancy rates
                int totalVacancies = 0;
                var hostelOccupancies = new List<HostelOccupancy>();
                foreach (var hostel in activeHostels.Take(5)) // Limit to 5 for chart
                {
                    var activeAssignments = await _context.HMAssignments
                        .CountAsync(a => a.HostelId == hostel.HostelId && a.IsActive && !a.IsDeleted);
                    var vacancies = hostel.TotalBeds - activeAssignments;
                    totalVacancies += vacancies;
                    hostelOccupancies.Add(new HostelOccupancy
                    {
                        Name = hostel.Name,
                        OccupancyRate = hostel.TotalBeds > 0 ? (int)((1.0 - (vacancies / (double)hostel.TotalBeds)) * 100) : 0
                    });
                }

                // Get expiring contracts
                var expiringContracts = await _context.HMHostels
                    .Where(h => !h.IsDeleted && h.IsActive &&
                                h.ContractEndDate != null &&
                                h.ContractEndDate.Value.Year == currentYear &&
                                h.ContractEndDate.Value.Month == currentMonth)
                    .OrderBy(h => h.ContractEndDate)
                    .ToListAsync();

                // Get pending maintenance requests count
                var pendingMaintenanceCount = await _context.HMMaintenanceRequests
                    .CountAsync(m => (m.ResolutionStatus == "Pending" || m.ResolutionStatus == "In Progress") && !m.IsDeleted);

                // Get recent maintenance requests
                var recentMaintenanceRequests = await _context.HMMaintenanceRequests
                    .Include(m => m.Hostel)
                    .Where(m => !m.IsDeleted)
                    .OrderByDescending(m => m.RequestDate)
                    .Take(5)
                    .ToListAsync();

                var model = new AdminDashboardViewModel
                {
                    AdminName = user?.Name ?? "Admin",
                    TotalHostels = activeHostels.Count,
                    TotalEmployees = employeeCount,
                    PendingMaintenanceRequests = pendingMaintenanceCount,
                    TotalVacancies = totalVacancies,
                    RecentMaintenanceRequests = recentMaintenanceRequests ?? new List<MaintenanceRequest>(),
                    ExpiringContracts = expiringContracts ?? new List<Hostel>(),
                    HostelOccupancies = hostelOccupancies
                };

                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AdminDashboard Error: {ex.Message}\nStackTrace: {ex.StackTrace}");
                TempData["Error"] = "An error occurred while loading the dashboard. Please try again.";
                return View(new AdminDashboardViewModel());
            }
        }

        // GET: api/Dashboard/Metrics
        [HttpGet("api/Dashboard/Metrics")]
        public async Task<IActionResult> GetMetrics()
        {
            try
            {
                var today = DateTime.Today;
                var activeHostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted && h.IsActive && (h.ContractEndDate == null || h.ContractEndDate > today))
                    .ToListAsync();

                int totalVacancies = 0;
                foreach (var hostel in activeHostels)
                {
                    var activeAssignments = await _context.HMAssignments
                        .CountAsync(a => a.HostelId == hostel.HostelId && a.IsActive && !a.IsDeleted);
                    totalVacancies += hostel.TotalBeds - activeAssignments;
                }

                var metrics = new
                {
                    TotalHostels = activeHostels.Count,
                    TotalEmployees = (await _userManager.GetUsersInRoleAsync("Employee"))?.Count ?? 0,
                    PendingMaintenanceRequests = await _context.HMMaintenanceRequests
                        .CountAsync(m => (m.ResolutionStatus == "Pending" || m.ResolutionStatus == "In Progress") && !m.IsDeleted),
                    TotalVacancies = totalVacancies
                };

                return Ok(metrics);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetMetrics Error: {ex.Message}");
                return StatusCode(500, new { Error = "Failed to fetch metrics" });
            }
        }

        // GET: api/Dashboard/Occupancy
        [HttpGet("api/Dashboard/Occupancy")]
        public async Task<IActionResult> GetOccupancy()
        {
            try
            {
                var hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted && h.IsActive)
                    .Take(5)
                    .ToListAsync();

                var occupancies = new List<HostelOccupancy>();
                foreach (var hostel in hostels)
                {
                    var activeAssignments = await _context.HMAssignments
                        .CountAsync(a => a.HostelId == hostel.HostelId && a.IsActive && !a.IsDeleted);
                    var vacancies = hostel.TotalBeds - activeAssignments;
                    occupancies.Add(new HostelOccupancy
                    {
                        Name = hostel.Name,
                        OccupancyRate = hostel.TotalBeds > 0 ? (int)((1.0 - (vacancies / (double)hostel.TotalBeds)) * 100) : 0
                    });
                }

                return Ok(occupancies);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetOccupancy Error: {ex.Message}");
                return StatusCode(500, new { Error = "Failed to fetch occupancy data" });
            }
        }

        // GET: api/Dashboard/MaintenanceStatus
        [HttpGet("api/Dashboard/MaintenanceStatus")]
        public async Task<IActionResult> GetMaintenanceStatus()
        {
            try
            {
                var maintenanceData = new
                {
                    Pending = await _context.HMMaintenanceRequests
                        .CountAsync(m => m.ResolutionStatus == "Pending" && !m.IsDeleted),
                    InProgress = await _context.HMMaintenanceRequests
                        .CountAsync(m => m.ResolutionStatus == "In Progress" && !m.IsDeleted),
                    Completed = await _context.HMMaintenanceRequests
                        .CountAsync(m => (m.ResolutionStatus == "Completed" || m.ResolutionStatus == "Resolved") && !m.IsDeleted)
                };
                return Ok(maintenanceData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetMaintenanceStatus Error: {ex.Message}");
                return StatusCode(500, new { Error = "Failed to fetch maintenance status data" });
            }
        }
    }
}