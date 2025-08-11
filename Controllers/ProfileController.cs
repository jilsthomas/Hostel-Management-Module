using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace HModule.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.HMUsers
                .Where(u => u.Id == userId && !u.IsDeleted)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound();
            }

            // Fetch current regular hostel assignment
            var regularAssignment = await _context.HMAssignments
                .Include(a => a.Hostel)
                .Where(a => a.EmployeeId == userId && a.IsActive && !a.IsDeleted)
                .FirstOrDefaultAsync();

            // Fetch current family hostel assignment
            var familyAssignment = await _context.FamilyHostelAssignments
                .Include(a => a.Hostel)
                .Where(a => a.UserId == userId && a.IsActive && !a.IsDeleted)
                .FirstOrDefaultAsync();

            // Fetch past regular hostel assignments
            var pastRegularAssignments = await _context.HMAssignments
                .Include(a => a.Hostel)
                .Where(a => a.EmployeeId == userId && !a.IsActive && !a.IsDeleted && a.EndDate != null)
                .Select(a => new HostelAssignmentViewModel
                {
                    HostelName = a.Hostel.Name,
                    Type = "Regular",
                    StartDate = a.StartDate,
                    EndDate = a.EndDate
                })
                .ToListAsync();

            // Fetch past family hostel assignments
            var pastFamilyAssignments = await _context.FamilyHostelAssignments
                .Include(a => a.Hostel)
                .Where(a => a.UserId == userId && !a.IsActive && !a.IsDeleted && a.EndDate != null)
                .Select(a => new HostelAssignmentViewModel
                {
                    HostelName = a.Hostel.Name,
                    Type = "Family",
                    StartDate = a.StartDate,
                    EndDate = a.EndDate
                })
                .ToListAsync();

            // Combine past assignments
            var pastAssignments = pastRegularAssignments.Concat(pastFamilyAssignments).OrderByDescending(a => a.StartDate).ToList();

            var model = new ProfileViewModel
            {
                EmployeeId = user.EmployeeId,
                Name = user.Name,
                Email = user.Email,
                Department = user.Department,
                Gender = user.Gender,
                IsFamilyEmployee = familyAssignment != null, // Infer family employee status
                HostelName = familyAssignment?.Hostel?.Name ?? regularAssignment?.Hostel?.Name,
                CurrentHostelStartDate = familyAssignment?.StartDate ?? regularAssignment?.StartDate,
                ProfilePicture = user.ProfilePicture,
                PastHostelAssignments = pastAssignments
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult EditProfilePicture()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfilePicture(IFormFile profilePicture)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.HMUsers
                .Where(u => u.Id == userId && !u.IsDeleted)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound();
            }

            if (profilePicture == null || profilePicture.Length == 0)
            {
                ModelState.AddModelError("profilePicture", "Please select an image file.");
                return View();
            }

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(profilePicture.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("profilePicture", "Only JPG, JPEG, or PNG files are allowed.");
                return View();
            }

            // Validate file size (max 2MB)
            if (profilePicture.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("profilePicture", "Image size must be less than 2MB.");
                return View();
            }

            // Convert image to byte array
            using (var memoryStream = new MemoryStream())
            {
                await profilePicture.CopyToAsync(memoryStream);
                user.ProfilePicture = memoryStream.ToArray();
            }

            _context.Update(user);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Profile picture updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProfilePicture()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.HMUsers
                .Where(u => u.Id == userId && !u.IsDeleted)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound();
            }

            if (user.ProfilePicture == null)
            {
                TempData["ErrorMessage"] = "No profile picture to delete.";
                return RedirectToAction(nameof(Index));
            }

            user.ProfilePicture = null;
            _context.Update(user);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Profile picture deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }

    public class ProfileViewModel
    {
        public string EmployeeId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Department { get; set; }
        public Gender Gender { get; set; }
        public bool IsFamilyEmployee { get; set; }
        public string? HostelName { get; set; }
        public DateTime? CurrentHostelStartDate { get; set; }
        public byte[]? ProfilePicture { get; set; }
        public List<HostelAssignmentViewModel> PastHostelAssignments { get; set; } = new();
    }

    public class HostelAssignmentViewModel
    {
        public string HostelName { get; set; } = null!;
        public string Type { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}