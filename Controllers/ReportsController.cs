using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule;
using System.Threading.Tasks;
using System.Linq;
using HModule.Models;


namespace HModule.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> HostelOccupancy(int? hostelId)
        {
            var viewModel = new HostelOccupancyViewModel
            {
                Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .ToListAsync()
            };

            if (hostelId.HasValue)
            {
                var selectedHostel = await _context.HMHostels
                    .FirstOrDefaultAsync(h => h.HostelId == hostelId && !h.IsDeleted);

                if (selectedHostel != null)
                {
                    viewModel.SelectedHostelId = selectedHostel.HostelId;
                    viewModel.HostelName = selectedHostel.Name;
                    viewModel.TotalBeds = selectedHostel.TotalBeds;
                    viewModel.OccupiedBeds = await _context.HMAssignments
                        .CountAsync(a => a.HostelId == hostelId && a.IsActive && !a.IsDeleted);

                    // Get current occupants
                    viewModel.CurrentOccupants = await _context.HMAssignments
                        .Include(a => a.User)
                        .Where(a => a.HostelId == hostelId && a.IsActive && !a.IsDeleted)
                        .OrderBy(a => a.User.Name)
                        .ToListAsync();
                }
            }

            return View(viewModel);
        }

        public async Task<IActionResult> AssignmentHistory(string searchQuery)
        {
            var assignments = _context.HMAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .Where(a => !a.IsDeleted);

            if (!string.IsNullOrEmpty(searchQuery))
            {
                searchQuery = searchQuery.ToLower();
                assignments = assignments.Where(a =>
                    a.User.Name.ToLower().Contains(searchQuery) ||
                    a.User.EmployeeId.ToLower().Contains(searchQuery) ||
                    a.Hostel.Name.ToLower().Contains(searchQuery));
            }

            return View(await assignments.OrderByDescending(a => a.StartDate).ToListAsync());
        }
    }
}

namespace HModule
{
    public class HostelOccupancyViewModel
    {
        public int? SelectedHostelId { get; set; }
        public string HostelName { get; set; } = null!;
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public List<Hostel> Hostels { get; set; } = new List<Hostel>();
        public List<HostelAssignment> CurrentOccupants { get; set; } = new List<HostelAssignment>();
    }
}