using HModule;
using HModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HModule.Controllers
{
    [Authorize]
    public class DesignationChangeRequestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<DesignationChangeRequestController> _logger;

        public DesignationChangeRequestController(
            ApplicationDbContext context,
            UserManager<User> userManager,
            ILogger<DesignationChangeRequestController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("Loading designation change requests for admin");
                var requests = await _context.DesignationChangeRequests
                    .Include(r => r.User)
                    .Where(r => !r.IsDeleted)
                    .ToListAsync();
                _logger.LogInformation("Loaded {Count} designation change requests", requests.Count);
                return View(requests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading designation change requests");
                TempData["Error"] = "An error occurred while loading requests.";
                return View(new List<DesignationChangeRequest>());
            }
        }

        [Authorize(Roles = "FamilyEmployee,Admin")]
        public async Task<IActionResult> Create()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    _logger.LogWarning("Create: User not found for {UserId}", User.Identity?.Name);
                    TempData["Error"] = "User not found.";
                    return RedirectToAction("Index", "FamilyHostelAssignments");
                }

                var model = new DesignationChangeRequest
                {
                    CurrentDesignation = user.Designation ?? "Not Assigned",
                    UserId = user.Id,
                    RequestDate = DateTime.UtcNow
                };

                ViewData["Designations"] = await _context.Designations.Select(d => d.Name).ToListAsync();
                _logger.LogInformation("Loaded designations for create view");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create view");
                TempData["Error"] = "An error occurred while loading the form.";
                return RedirectToAction("Index", "FamilyHostelAssignments");
            }
        }

        [HttpPost]
        [Authorize(Roles = "FamilyEmployee,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,CurrentDesignation,RequestedDesignation")] DesignationChangeRequest request)
        {
            try
            {
                _logger.LogInformation("Create POST: UserId={UserId}, Current={Current}, Requested={Requested}",
                    request.UserId, request.CurrentDesignation, request.RequestedDesignation);

                ModelState.Remove("User");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState invalid: {Errors}", string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    TempData["Error"] = "Invalid request data.";
                    ViewData["Designations"] = await _context.Designations.Select(d => d.Name).ToListAsync();
                    return View(request);
                }

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                {
                    _logger.LogWarning("Create: User not found for ID {UserId}", request.UserId);
                    TempData["Error"] = "User not found.";
                    return RedirectToAction("MyRequests", "DesignationChangeRequest");
                }

                if (!await _context.Designations.AnyAsync(d => d.Name == request.RequestedDesignation))
                {
                    _logger.LogWarning("Requested designation {Designation} does not exist", request.RequestedDesignation);
                    ModelState.AddModelError("RequestedDesignation", "Selected designation does not exist.");
                    ViewData["Designations"] = await _context.Designations.Select(d => d.Name).ToListAsync();
                    return View(request);
                }

                request.RequestDate = DateTime.UtcNow;
                request.Status = "Pending";
                request.IsDeleted = false;
                _context.DesignationChangeRequests.Add(request);

                _context.FamilyNotifications.Add(new FamilyNotification
                {
                    UserId = user.Id,
                    Message = $"Your designation change request to '{request.RequestedDesignation}' has been submitted.",
                    CreatedDate = DateTime.UtcNow,
                    IsRead = false,
                    IsDeleted = false
                });

                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                foreach (var admin in admins)
                {
                    _context.FamilyNotifications.Add(new FamilyNotification
                    {
                        UserId = admin.Id,
                        Message = $"New designation change request from {user.Name} to '{request.RequestedDesignation}'.",
                        CreatedDate = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    });
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Saved designation change request and notifications");
                TempData["SuccessMessage"] = "Designation change request submitted successfully.";
                return RedirectToAction("MyRequests", "DesignationChangeRequest");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting designation change request");
                TempData["Error"] = "An error occurred while submitting the request.";
                ViewData["Designations"] = await _context.Designations.Select(d => d.Name).ToListAsync();
                return View(request);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string adminComments)
        {
            try
            {
                _logger.LogInformation("Approve POST: RequestId={Id}, AdminComments={AdminComments}", id, adminComments);
                var request = await _context.DesignationChangeRequests
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.RequestId == id && !r.IsDeleted);
                if (request == null)
                {
                    _logger.LogWarning("Approve: Request not found for ID {Id}", id);
                    return Json(new { success = false, message = "Request not found." });
                }
                if (!await _context.Designations.AnyAsync(d => d.Name == request.RequestedDesignation))
                {
                    _logger.LogWarning("Approve: Requested designation {Designation} does not exist", request.RequestedDesignation);
                    return Json(new { success = false, message = "Requested designation does not exist." });
                }
                request.Status = "Approved";
                request.ActionDate = DateTime.UtcNow;
                request.AdminComments = adminComments;
                request.User.Designation = request.RequestedDesignation;
                _context.FamilyNotifications.Add(new FamilyNotification
                {
                    UserId = request.UserId,
                    Message = $"Your designation change request to '{request.RequestedDesignation}' has been approved. Comments: {adminComments ?? "None"}",
                    CreatedDate = DateTime.UtcNow,
                    IsRead = false,
                    IsDeleted = false
                });
                await _context.SaveChangesAsync();
                _logger.LogInformation("Approved designation change request {Id}", id);
                return Json(new { success = true, message = "Request approved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving designation change request {Id}", id);
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string adminComments)
        {
            try
            {
                _logger.LogInformation("Reject POST: RequestId={Id}, AdminComments={AdminComments}", id, adminComments);
                var request = await _context.DesignationChangeRequests
                    .FirstOrDefaultAsync(r => r.RequestId == id && !r.IsDeleted);
                if (request == null)
                {
                    _logger.LogWarning("Reject: Request not found for ID {Id}", id);
                    return Json(new { success = false, message = "Request not found." });
                }
                request.Status = "Rejected";
                request.ActionDate = DateTime.UtcNow;
                request.AdminComments = adminComments;
                _context.FamilyNotifications.Add(new FamilyNotification
                {
                    UserId = request.UserId,
                    Message = $"Your designation change request to '{request.RequestedDesignation}' has been rejected. Comments: {adminComments ?? "None"}",
                    CreatedDate = DateTime.UtcNow,
                    IsRead = false,
                    IsDeleted = false
                });
                await _context.SaveChangesAsync();
                _logger.LogInformation("Rejected designation change request {Id}", id);
                return Json(new { success = true, message = "Request rejected successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting designation change request {Id}", id);
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [Authorize(Roles = "FamilyEmployee")]
        public async Task<IActionResult> MyRequests()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("MyRequests: User ID not found for current user");
                    TempData["Error"] = "User not authenticated.";
                    return RedirectToAction("Login", "Account");
                }

                var requests = await _context.DesignationChangeRequests
                    .Where(r => r.UserId == userId && !r.IsDeleted)
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();

                _logger.LogInformation("Loaded {Count} designation change requests for user {UserId}", requests.Count, userId);
                return View(requests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading my designation change requests for user {UserId}", User.FindFirstValue(ClaimTypes.NameIdentifier));
                TempData["Error"] = "An error occurred while loading your requests.";
                return View(new List<DesignationChangeRequest>());
            }
        }
    }
}