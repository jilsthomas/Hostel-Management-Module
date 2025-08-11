using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using HModule;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace HModule.Controllers
{
    public class FamilyHostelAssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public FamilyHostelAssignmentsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var assignments = await _context.FamilyHostelAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .Where(a => !a.IsDeleted)
                .ToListAsync();
            return View(assignments);
        }

        public async Task<IActionResult> Create()
        {
            var familyEmployees = await _userManager.GetUsersInRoleAsync("FamilyEmployee");
            ViewData["Users"] = familyEmployees
                .Where(u => !u.IsDeleted)
                .ToList();

            ViewData["Hostels"] = await _context.FamilyHostels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            var model = new FamilyHostelAssignment
            {
                StartDate = DateTime.Today,
                IsActive = true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FamilyHostelAssignment assignment, bool replaceExisting = false)
        {
            ModelState.Remove("SlabAmount");
            ModelState.Remove("EmployeeContribution");
            ModelState.Remove("User");
            ModelState.Remove("Hostel");

            if (string.IsNullOrEmpty(assignment.UserId))
            {
                ModelState.AddModelError("UserId", "Please select a user.");
            }

            if (assignment.HostelId <= 0)
            {
                ModelState.AddModelError("HostelId", "Please select a hostel.");
            }

            var hostel = await _context.FamilyHostels.FindAsync(assignment.HostelId);
            if (hostel == null)
            {
                ModelState.AddModelError("HostelId", "Invalid hostel selected.");
            }

            var user = await _userManager.FindByIdAsync(assignment.UserId);
            if (user == null)
            {
                ModelState.AddModelError("UserId", "Invalid user selected.");
            }
            else if (!await _userManager.IsInRoleAsync(user, "FamilyEmployee"))
            {
                ModelState.AddModelError("UserId", "Selected user is not a Family Employee.");
            }

            // Check for existing active assignment
            var existingAssignment = await _context.FamilyHostelAssignments
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.HostelId == assignment.HostelId && a.IsActive && !a.IsDeleted);

            if (existingAssignment != null && !replaceExisting)
            {
                ModelState.AddModelError("HostelId", $"This hostel is currently assigned to {existingAssignment.User.Name}. Please confirm to reassign.");
            }
            else if (existingAssignment != null && replaceExisting)
            {
                // Deactivate existing assignment
                existingAssignment.IsActive = false;
                existingAssignment.EndDate = DateTime.Now;
                _context.Update(existingAssignment);
            }

            // Calculate SlabAmount and EmployeeContribution
            if (hostel != null && user != null)
            {
                var designation = await _context.Designations
                    .FirstOrDefaultAsync(d => d.Name == user.Designation);

                if (designation == null)
                {
                    ModelState.AddModelError("UserId", $"Designation '{user.Designation}' not found for the selected user.");
                }
                else
                {
                    assignment.SlabAmount = designation.SlabAmount;
                    assignment.EmployeeContribution = hostel.RentAmount > assignment.SlabAmount
                        ? hostel.RentAmount - assignment.SlabAmount
                        : 0;

                    if (assignment.SlabAmount <= 0)
                    {
                        ModelState.AddModelError("SlabAmount", "Slab amount must be greater than zero.");
                    }
                }
            }

            // Validate start and end dates
            if (assignment.EndDate.HasValue && assignment.StartDate > assignment.EndDate.Value)
            {
                ModelState.AddModelError("EndDate", "End date cannot be earlier than start date.");
            }

            if (ModelState.IsValid)
            {
                assignment.IsDeleted = false;
                _context.Add(assignment);

                // Create notification for the assigned user
                if (user != null && hostel != null)
                {
                    _context.FamilyNotifications.Add(new FamilyNotification
                    {
                        UserId = user.Id,
                        Message = $"You have been assigned to hostel ID '{hostel.HostelId}'.",
                        CreatedDate = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    });
                }

                // Create notifications for admins
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                foreach (var admin in admins)
                {
                    if (user != null && hostel != null)
                    {
                        _context.FamilyNotifications.Add(new FamilyNotification
                        {
                            UserId = admin.Id,
                            Message = $"{user.Name} has been assigned to hostel ID '{hostel.HostelId}'.",
                            CreatedDate = DateTime.UtcNow,
                            IsRead = false,
                            IsDeleted = false
                        });
                    }
                }

                // Notify previous user if reassigned
                if (existingAssignment != null && replaceExisting && existingAssignment.User != null && hostel != null)
                {
                    _context.FamilyNotifications.Add(new FamilyNotification
                    {
                        UserId = existingAssignment.User.Id,
                        Message = $"Your assignment to hostel ID '{hostel.HostelId}' has been deactivated.",
                        CreatedDate = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    });
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Family hostel assignment created successfully.";
                return RedirectToAction(nameof(Index));
            }

            var familyEmployees = await _userManager.GetUsersInRoleAsync("FamilyEmployee");
            ViewData["Users"] = familyEmployees
                .Where(u => !u.IsDeleted)
                .ToList();

            ViewData["Hostels"] = await _context.FamilyHostels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            return View(assignment);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var assignment = await _context.FamilyHostelAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (assignment == null)
            {
                return NotFound();
            }

            var familyEmployees = await _userManager.GetUsersInRoleAsync("FamilyEmployee");
            ViewData["Users"] = familyEmployees
                .Where(u => !u.IsDeleted)
                .ToList();

            ViewData["Hostels"] = await _context.FamilyHostels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FamilyHostelAssignment assignment, bool replaceExisting = false)
        {
            if (id != assignment.AssignmentId)
            {
                return NotFound();
            }

            ModelState.Remove("SlabAmount");
            ModelState.Remove("EmployeeContribution");
            ModelState.Remove("User");
            ModelState.Remove("Hostel");

            if (string.IsNullOrEmpty(assignment.UserId))
            {
                ModelState.AddModelError("UserId", "Please select a user.");
            }

            if (assignment.HostelId <= 0)
            {
                ModelState.AddModelError("HostelId", "Please select a hostel.");
            }

            var hostel = await _context.FamilyHostels.FindAsync(assignment.HostelId);
            if (hostel == null)
            {
                ModelState.AddModelError("HostelId", "Invalid hostel selected.");
            }

            var user = await _userManager.FindByIdAsync(assignment.UserId);
            if (user == null)
            {
                ModelState.AddModelError("UserId", "Invalid user selected.");
            }
            else if (!await _userManager.IsInRoleAsync(user, "FamilyEmployee"))
            {
                ModelState.AddModelError("UserId", "Selected user is not a Family Employee.");
            }

            // Check for existing active assignment (exclude current assignment)
            var existingAssignment = await _context.FamilyHostelAssignments
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.HostelId == assignment.HostelId && a.IsActive && !a.IsDeleted && a.AssignmentId != assignment.AssignmentId);

            if (existingAssignment != null && !replaceExisting)
            {
                ModelState.AddModelError("HostelId", $"This hostel is currently assigned to {existingAssignment.User.Name}. Please confirm to reassign.");
            }
            else if (existingAssignment != null && replaceExisting)
            {
                existingAssignment.IsActive = false;
                existingAssignment.EndDate = DateTime.Now;
                _context.Update(existingAssignment);
            }

            if (hostel != null && user != null)
            {
                var designation = await _context.Designations
                    .FirstOrDefaultAsync(d => d.Name == user.Designation);

                if (designation == null)
                {
                    ModelState.AddModelError("UserId", $"Designation '{user.Designation}' not found for the selected user.");
                }
                else
                {
                    assignment.SlabAmount = designation.SlabAmount;
                    assignment.EmployeeContribution = hostel.RentAmount > assignment.SlabAmount
                        ? hostel.RentAmount - assignment.SlabAmount
                        : 0;

                    if (assignment.SlabAmount <= 0)
                    {
                        ModelState.AddModelError("SlabAmount", "Slab amount must be greater than zero.");
                    }
                }
            }

            if (assignment.EndDate.HasValue && assignment.StartDate > assignment.EndDate.Value)
            {
                ModelState.AddModelError("EndDate", "End date cannot be earlier than start date.");
            }

            // Set EndDate if IsActive is false
            if (!assignment.IsActive && !assignment.EndDate.HasValue)
            {
                assignment.EndDate = DateTime.Now;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Get the original assignment to compare changes
                    var originalAssignment = await _context.FamilyHostelAssignments
                        .AsNoTracking()
                        .Include(a => a.User)
                        .Include(a => a.Hostel)
                        .FirstOrDefaultAsync(a => a.AssignmentId == assignment.AssignmentId);

                    _context.Update(assignment);

                    // Create notifications only if UserId or HostelId has changed
                    if (originalAssignment != null && (originalAssignment.UserId != assignment.UserId || originalAssignment.HostelId != assignment.HostelId))
                    {
                        // Notify the new assigned user
                        if (user != null && hostel != null)
                        {
                            _context.FamilyNotifications.Add(new FamilyNotification
                            {
                                UserId = user.Id,
                                Message = $"Your hostel assignment has been updated to ID '{hostel.HostelId}'.",
                                CreatedDate = DateTime.UtcNow,
                                IsRead = false,
                                IsDeleted = false
                            });
                        }

                        // Notify admins
                        var admins = await _userManager.GetUsersInRoleAsync("Admin");
                        foreach (var admin in admins)
                        {
                            if (user != null && hostel != null)
                            {
                                _context.FamilyNotifications.Add(new FamilyNotification
                                {
                                    UserId = admin.Id,
                                    Message = $"{user.Name}'s hostel assignment has been updated to ID '{hostel.HostelId}'.",
                                    CreatedDate = DateTime.UtcNow,
                                    IsRead = false,
                                    IsDeleted = false
                                });
                            }
                        }

                        // Notify the previous user if the UserId changed
                        if (originalAssignment.UserId != assignment.UserId && originalAssignment.User != null && originalAssignment.Hostel != null)
                        {
                            _context.FamilyNotifications.Add(new FamilyNotification
                            {
                                UserId = originalAssignment.UserId,
                                Message = $"Your assignment to hostel ID '{originalAssignment.Hostel.HostelId}' has been deactivated.",
                                CreatedDate = DateTime.UtcNow,
                                IsRead = false,
                                IsDeleted = false
                            });
                        }
                    }

                    // Notify previous user if reassigned due to replaceExisting
                    if (existingAssignment != null && replaceExisting && existingAssignment.User != null && hostel != null)
                    {
                        _context.FamilyNotifications.Add(new FamilyNotification
                        {
                            UserId = existingAssignment.User.Id,
                            Message = $"Your assignment to hostel ID '{hostel.HostelId}' has been deactivated.",
                            CreatedDate = DateTime.UtcNow,
                            IsRead = false,
                            IsDeleted = false
                        });
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Family hostel assignment updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FamilyHostelAssignmentExists(assignment.AssignmentId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var familyEmployees = await _userManager.GetUsersInRoleAsync("FamilyEmployee");
            ViewData["Users"] = familyEmployees
                .Where(u => !u.IsDeleted)
                .ToList();

            ViewData["Hostels"] = await _context.FamilyHostels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            return View(assignment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignmentAmounts(string userId, int hostelId)
        {
            if (string.IsNullOrEmpty(userId) || hostelId <= 0)
            {
                return Json(new { success = false, message = "Invalid input parameters", rentAmount = 0, slabAmount = 0, employeeContribution = 0 });
            }

            var hostel = await _context.FamilyHostels.FindAsync(hostelId);
            if (hostel == null)
            {
                return Json(new { success = false, message = "Hostel not found", rentAmount = 0, slabAmount = 0, employeeContribution = 0 });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !await _userManager.IsInRoleAsync(user, "FamilyEmployee"))
            {
                return Json(new
                {
                    success = false,
                    message = "User not found or not a family employee",
                    rentAmount = hostel.RentAmount,
                    slabAmount = 0,
                    employeeContribution = 0
                });
            }

            var designation = await _context.Designations
                .FirstOrDefaultAsync(d => d.Name == user.Designation);

            if (designation == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Designation not found for user",
                    rentAmount = hostel.RentAmount,
                    slabAmount = 0,
                    employeeContribution = 0
                });
            }

            var slabAmount = designation.SlabAmount;
            var employeeContribution = hostel.RentAmount > slabAmount
                ? hostel.RentAmount - slabAmount
                : 0;

            return Json(new
            {
                success = true,
                rentAmount = hostel.RentAmount,
                slabAmount,
                employeeContribution
            });
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var assignment = await _context.FamilyHostelAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .FirstOrDefaultAsync(a => a.AssignmentId == id && !a.IsDeleted);

            if (assignment == null)
            {
                return NotFound();
            }

            return View(assignment);
        }

        [HttpGet]
        public async Task<IActionResult> CheckHostelAssignment(int hostelId)
        {
            if (hostelId <= 0)
            {
                return Json(new { isAssigned = false });
            }

            var existingAssignment = await _context.FamilyHostelAssignments
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.HostelId == hostelId && a.IsActive && !a.IsDeleted);

            if (existingAssignment == null)
            {
                return Json(new { isAssigned = false });
            }

            return Json(new
            {
                isAssigned = true,
                currentUser = existingAssignment.User.Name,
                assignmentId = existingAssignment.AssignmentId
            });
        }

        private bool FamilyHostelAssignmentExists(int id)
        {
            return _context.FamilyHostelAssignments.Any(e => e.AssignmentId == id);
        }
    }
}