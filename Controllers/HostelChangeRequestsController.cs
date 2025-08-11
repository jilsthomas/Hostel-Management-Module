using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using System.Threading.Tasks;
using System.Linq;

namespace HModule.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HostelChangeRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HostelChangeRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _context.HMHostelChangeRequests
                .Include(r => r.User)
                .Include(r => r.CurrentHostel)
                .Include(r => r.RequestedHostel)
                .Where(r => !r.IsDeleted)
                .OrderBy(r => r.CreatedDate)
                .ToListAsync();
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .ToListAsync();
            ViewBag.Users = await _context.HMUsers
                .Where(u => !u.IsDeleted)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HostelChangeRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Hostels = await _context.HMHostels.Where(h => !h.IsDeleted).ToListAsync();
                ViewBag.Users = await _context.HMUsers.Where(u => !u.IsDeleted).ToListAsync();
                return View(request);
            }

            var user = await _context.HMUsers
                .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted);
            if (user == null)
            {
                ModelState.AddModelError("", "Selected user does not exist.");
                ViewBag.Hostels = await _context.HMHostels.Where(h => !h.IsDeleted).ToListAsync();
                ViewBag.Users = await _context.HMUsers.Where(u => !u.IsDeleted).ToListAsync();
                return View(request);
            }

            var currentHostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == request.CurrentHostelId && !h.IsDeleted);
            if (currentHostel == null)
            {
                ModelState.AddModelError("", "Current hostel does not exist.");
                ViewBag.Hostels = await _context.HMHostels.Where(h => !h.IsDeleted).ToListAsync();
                ViewBag.Users = await _context.HMUsers.Where(u => !u.IsDeleted).ToListAsync();
                return View(request);
            }

            var requestedHostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == request.RequestedHostelId && !h.IsDeleted);
            if (requestedHostel == null)
            {
                ModelState.AddModelError("", "Requested hostel does not exist.");
                ViewBag.Hostels = await _context.HMHostels.Where(h => !h.IsDeleted).ToListAsync();
                ViewBag.Users = await _context.HMUsers.Where(u => !u.IsDeleted).ToListAsync();
                return View(request);
            }

            // Check requested hostel capacity
            var activeAssignments = await _context.HMAssignments
                .CountAsync(a => a.HostelId == request.RequestedHostelId && a.IsActive && !a.IsDeleted);
            if (activeAssignments >= requestedHostel.TotalBeds)
            {
                ModelState.AddModelError("", $"Requested hostel {requestedHostel.Name} has reached its capacity of {requestedHostel.TotalBeds} employees.");
                ViewBag.Hostels = await _context.HMHostels.Where(h => !h.IsDeleted).ToListAsync();
                ViewBag.Users = await _context.HMUsers.Where(u => !u.IsDeleted).ToListAsync();
                return View(request);
            }

            // Check gender compatibility
            if (user.Gender != requestedHostel.Gender)
            {
                ModelState.AddModelError("", $"Employee gender ({user.Gender}) does not match requested hostel gender ({requestedHostel.Gender}).");
                ViewBag.Hostels = await _context.HMHostels.Where(h => !h.IsDeleted).ToListAsync();
                ViewBag.Users = await _context.HMUsers.Where(u => !u.IsDeleted).ToListAsync();
                return View(request);
            }

            request.CreatedDate = DateTime.Now; // Fixed: Use CreatedDate instead of RequestDate
            request.Status = "Pending";
            _context.HMHostelChangeRequests.Add(request);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.HMHostelChangeRequests
                .Include(r => r.User)
                .Include(r => r.RequestedHostel)
                .FirstOrDefaultAsync(r => r.RequestId == id && !r.IsDeleted);
            if (request == null)
            {
                return NotFound();
            }

            // Check requested hostel capacity
            var activeAssignments = await _context.HMAssignments
                .CountAsync(a => a.HostelId == request.RequestedHostelId && a.IsActive && !a.IsDeleted);
            if (activeAssignments >= request.RequestedHostel.TotalBeds)
            {
                TempData["Error"] = $"Cannot approve: {request.RequestedHostel.Name} has reached its capacity of {request.RequestedHostel.TotalBeds} employees.";
                return RedirectToAction(nameof(Index));
            }

            // Check gender compatibility
            var user = await _context.HMUsers
                .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted);
            if (user == null || user.Gender != request.RequestedHostel.Gender)
            {
                TempData["Error"] = $"Cannot approve: Employee gender does not match requested hostel gender.";
                return RedirectToAction(nameof(Index));
            }

            // Mark existing assignment as vacated
            var existingAssignment = await _context.HMAssignments
                .FirstOrDefaultAsync(a => a.EmployeeId == request.UserId && a.HostelId == request.CurrentHostelId && a.IsActive && !a.IsDeleted);
            if (existingAssignment != null)
            {
                existingAssignment.IsActive = false;
                existingAssignment.EndDate = DateTime.Now;
                _context.Update(existingAssignment);
            }

            // Create new assignment
            var newAssignment = new HostelAssignment
            {
                EmployeeId = request.UserId,
                HostelId = request.RequestedHostelId,
                StartDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false
            };
            _context.HMAssignments.Add(newAssignment);

            // Update request status
            request.Status = "Approved";
            await _context.SaveChangesAsync();

            // Notify user
            _context.HMNotifications.Add(new Notification
            {
                UserId = request.UserId,
                Message = $"Your hostel change request to {request.RequestedHostel.Name} has been approved.",
                Type = "HostelChange",
                IsRead = false,
                CreatedDate = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}