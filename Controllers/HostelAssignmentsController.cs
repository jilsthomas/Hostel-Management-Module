using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule;
using HModule.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System;
using ClosedXML.Excel;
using System.IO;

namespace HModule.Controllers
{
    [Authorize]
    public class HostelAssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HostelAssignmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchQuery)
        {
            var assignments = _context.HMAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .Where(a => a.IsActive && !a.IsDeleted);

            if (!string.IsNullOrEmpty(searchQuery))
            {
                searchQuery = searchQuery.ToLower();
                assignments = assignments.Where(a =>
                    a.User.Name.ToLower().Contains(searchQuery) ||
                    a.User.EmployeeId.ToLower().Contains(searchQuery) ||
                    a.Hostel.Name.ToLower().Contains(searchQuery));
            }

            return View(await assignments.ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> History(string searchQuery, string hostelId, DateTime? startDate, DateTime? endDate)
        {
            var assignments = _context.HMAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                searchQuery = searchQuery.ToLower();
                assignments = assignments.Where(a =>
                    (a.User != null && a.User.Name.ToLower().Contains(searchQuery)) ||
                    a.EmployeeId.ToLower().Contains(searchQuery) ||
                    (a.Hostel != null && a.Hostel.Name.ToLower().Contains(searchQuery)));
            }

            if (!string.IsNullOrEmpty(hostelId) && int.TryParse(hostelId, out int hId))
            {
                assignments = assignments.Where(a => a.HostelId == hId);
            }

            if (startDate.HasValue)
            {
                assignments = assignments.Where(a => a.StartDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                assignments = assignments.Where(a => a.EndDate == null || a.EndDate <= endDate.Value);
            }

            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .Select(h => new { h.HostelId, h.Name })
                .ToListAsync();
            ViewBag.SearchQuery = searchQuery;
            ViewBag.HostelId = hostelId;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(await assignments.ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportToExcel(string searchQuery, string hostelId, DateTime? startDate, DateTime? endDate, int? sortColumn, string sortDirection)
        {
            var assignments = _context.HMAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                searchQuery = searchQuery.ToLower();
                assignments = assignments.Where(a =>
                    (a.User != null && a.User.Name.ToLower().Contains(searchQuery)) ||
                    a.EmployeeId.ToLower().Contains(searchQuery) ||
                    (a.Hostel != null && a.Hostel.Name.ToLower().Contains(searchQuery)));
            }

            if (!string.IsNullOrEmpty(hostelId) && int.TryParse(hostelId, out int hId))
            {
                assignments = assignments.Where(a => a.HostelId == hId);
            }

            if (startDate.HasValue)
            {
                assignments = assignments.Where(a => a.StartDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                assignments = assignments.Where(a => a.EndDate == null || a.EndDate <= endDate.Value);
            }

            // Apply sorting based on DataTable column index
            if (sortColumn.HasValue && !string.IsNullOrEmpty(sortDirection))
            {
                bool isDescending = sortDirection.ToLower() == "desc";
                switch (sortColumn.Value)
                {
                    case 0: // Employee Name
                        assignments = isDescending
                            ? assignments.OrderByDescending(a => a.User != null ? a.User.Name : string.Empty)
                            : assignments.OrderBy(a => a.User != null ? a.User.Name : string.Empty);
                        break;
                    case 1: // Employee ID
                        assignments = isDescending
                            ? assignments.OrderByDescending(a => a.User != null ? a.User.EmployeeId : string.Empty)
                            : assignments.OrderBy(a => a.User != null ? a.User.EmployeeId : string.Empty);
                        break;
                    case 2: // Hostel Name
                        assignments = isDescending
                            ? assignments.OrderByDescending(a => a.Hostel != null ? a.Hostel.Name : string.Empty)
                            : assignments.OrderBy(a => a.Hostel != null ? a.Hostel.Name : string.Empty);
                        break;
                    case 3: // Start Date
                        assignments = isDescending
                            ? assignments.OrderByDescending(a => a.StartDate)
                            : assignments.OrderBy(a => a.StartDate);
                        break;
                    case 4: // End Date
                        assignments = isDescending
                            ? assignments.OrderByDescending(a => a.EndDate.HasValue ? a.EndDate : DateTime.MaxValue)
                            : assignments.OrderBy(a => a.EndDate.HasValue ? a.EndDate : DateTime.MaxValue);
                        break;
                    case 5: // Status
                        assignments = isDescending
                            ? assignments.OrderByDescending(a => a.IsActive)
                            : assignments.OrderBy(a => a.IsActive);
                        break;
                    default:
                        assignments = assignments.OrderByDescending(a => a.StartDate); // Default sort
                        break;
                }
            }
            else
            {
                // Default sort (Start Date, descending)
                assignments = assignments.OrderByDescending(a => a.StartDate);
            }

            var assignmentList = await assignments.ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Hostel Assignment History");

                // Title
                worksheet.Cell("A1").Value = "Hostel Assignment History";
                worksheet.Range("A1:F1").Merge().Style
                    .Font.SetBold()
                    .Font.SetFontSize(16)
                    .Font.SetFontColor(XLColor.White)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#6366F1"))
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                // Report generated timestamp
                worksheet.Cell("A2").Value = $"Generated on: {DateTime.Now:dd-MMM-yyyy HH:mm:ss}";
                worksheet.Range("A2:F2").Merge().Style
                    .Font.SetFontSize(10)
                    .Font.SetFontColor(XLColor.Gray)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                // Headers
                var headers = new[] { "Employee Name", "Employee ID", "Hostel Name", "Start Date", "End Date", "Status" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(4, i + 1).Value = headers[i];
                    worksheet.Cell(4, i + 1).Style
                        .Font.SetBold()
                        .Font.SetFontColor(XLColor.White)
                        .Fill.SetBackgroundColor(XLColor.FromHtml("#4B5563"))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                }

                // Data
                int row = 5;
                foreach (var item in assignmentList)
                {
                    worksheet.Cell(row, 1).Value = item.User?.Name ?? "N/A";
                    worksheet.Cell(row, 2).Value = item.User?.EmployeeId ?? "N/A";
                    worksheet.Cell(row, 3).Value = item.Hostel?.Name ?? "N/A";
                    worksheet.Cell(row, 4).Value = item.StartDate.ToString("dd-MMM-yyyy");
                    worksheet.Cell(row, 5).Value = item.EndDate?.ToString("dd-MMM-yyyy") ?? "Current";
                    worksheet.Cell(row, 6).Value = item.IsActive ? "Active" : "Inactive";

                    // Styling
                    worksheet.Range(row, 1, row, 6).Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Font.SetFontSize(10);

                    // Alternate row coloring
                    if (row % 2 == 0)
                    {
                        worksheet.Range(row, 1, row, 6).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F9FAFB"));
                    }

                    row++;
                }

                // Auto-adjust column widths
                worksheet.Columns(1, 6).AdjustToContents();

                // Add borders to entire data range
                worksheet.Range(4, 1, row - 1, 6).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                // Save to stream
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Hostel_Assignment_History_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                }
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Users = await _context.HMUsers
                .Where(u => !u.IsDeleted)
                .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                    _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                .ToListAsync();
            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                .ToListAsync();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HostelAssignment assignment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                        _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                    .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                    .ToListAsync();
                return View(assignment);
            }

            var user = await _context.HMUsers
                .FirstOrDefaultAsync(u => u.Id == assignment.EmployeeId && !u.IsDeleted);
            if (user == null)
            {
                ModelState.AddModelError("", "Selected user does not exist.");
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                        _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                    .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                    .ToListAsync();
                return View(assignment);
            }

            var hostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == assignment.HostelId && !h.IsDeleted);
            if (hostel == null)
            {
                ModelState.AddModelError("", "Selected hostel does not exist.");
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                        _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                    .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                    .ToListAsync();
                return View(assignment);
            }

            if (user.Gender != hostel.Gender)
            {
                ModelState.AddModelError("", $"Employee gender ({user.Gender}) does not match hostel gender ({hostel.Gender}).");
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                        _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                    .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                    .ToListAsync();
                return View(assignment);
            }

            var activeAssignments = await _context.HMAssignments
                .CountAsync(a => a.HostelId == assignment.HostelId && a.IsActive && !a.IsDeleted);
            if (activeAssignments >= hostel.TotalBeds)
            {
                ModelState.AddModelError("", $"Hostel {hostel.Name} has reached its capacity of {hostel.TotalBeds} employees.");
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                        _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                    .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                    .ToListAsync();
                return View(assignment);
            }

            var existingAssignment = await _context.HMAssignments
                .FirstOrDefaultAsync(a => a.EmployeeId == assignment.EmployeeId && a.IsActive && !a.IsDeleted);
            if (existingAssignment != null)
            {
                existingAssignment.IsActive = false;
                existingAssignment.EndDate = DateTime.Now;
                _context.Update(existingAssignment);
                TempData["ShowAlert"] = "true";
            }

            assignment.StartDate = DateTime.Now;
            assignment.IsActive = true;
            _context.HMAssignments.Add(assignment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var assignment = await _context.HMAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .FirstOrDefaultAsync(a => a.AssignmentId == id && !a.IsDeleted);
            if (assignment == null)
            {
                return NotFound();
            }

            ViewBag.Users = await _context.HMUsers
                .Where(u => !u.IsDeleted)
                .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                    _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                .ToListAsync();
            ViewBag.Hostels = await _context.HMHostels
                .Where(h => !h.IsDeleted)
                .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                .ToListAsync();
            return View(assignment);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HostelAssignment assignment)
        {
            if (id != assignment.AssignmentId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Users = await _context.HMUsers
                    .Where(u => !u.IsDeleted)
                    .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                        _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                    .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                    .ToListAsync();
                ViewBag.Hostels = await _context.HMHostels
                    .Where(h => !h.IsDeleted)
                    .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                    .ToListAsync();
                return View(assignment);
            }

            try
            {
                var existingAssignment = await _context.HMAssignments
                    .FirstOrDefaultAsync(a => a.AssignmentId == id && !a.IsDeleted);
                if (existingAssignment == null)
                {
                    return NotFound();
                }

                var user = await _context.HMUsers
                    .FirstOrDefaultAsync(u => u.Id == assignment.EmployeeId && !u.IsDeleted);
                if (user == null)
                {
                    ModelState.AddModelError("", "Selected user does not exist.");
                    ViewBag.Users = await _context.HMUsers
                        .Where(u => !u.IsDeleted)
                        .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                            _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                        .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                        .ToListAsync();
                    ViewBag.Hostels = await _context.HMHostels
                        .Where(h => !h.IsDeleted)
                        .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                        .ToListAsync();
                    return View(assignment);
                }

                var hostel = await _context.HMHostels
                    .FirstOrDefaultAsync(h => h.HostelId == assignment.HostelId && !h.IsDeleted);
                if (hostel == null)
                {
                    ModelState.AddModelError("", "Selected hostel does not exist.");
                    ViewBag.Users = await _context.HMUsers
                        .Where(u => !u.IsDeleted)
                        .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                            _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                        .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                        .ToListAsync();
                    ViewBag.Hostels = await _context.HMHostels
                        .Where(h => !h.IsDeleted)
                        .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                        .ToListAsync();
                    return View(assignment);
                }

                if (user.Gender != hostel.Gender)
                {
                    ModelState.AddModelError("", $"Employee gender ({user.Gender}) does not match hostel gender ({hostel.Gender}).");
                    ViewBag.Users = await _context.HMUsers
                        .Where(u => !u.IsDeleted)
                        .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                            _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                        .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                        .ToListAsync();
                    ViewBag.Hostels = await _context.HMHostels
                        .Where(h => !h.IsDeleted)
                        .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                        .ToListAsync();
                    return View(assignment);
                }

                var activeAssignments = await _context.HMAssignments
                    .CountAsync(a => a.HostelId == assignment.HostelId && a.IsActive && !a.IsDeleted && a.AssignmentId != id);
                if (activeAssignments >= hostel.TotalBeds)
                {
                    ModelState.AddModelError("", $"Hostel {hostel.Name} has reached its capacity of {hostel.TotalBeds} employees.");
                    ViewBag.Users = await _context.HMUsers
                        .Where(u => !u.IsDeleted)
                        .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id &&
                            _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "FamilyEmployee")))
                        .Select(u => new { u.Id, u.Name, u.EmployeeId, u.Gender })
                        .ToListAsync();
                    ViewBag.Hostels = await _context.HMHostels
                        .Where(h => !h.IsDeleted)
                        .Select(h => new { h.HostelId, h.Name, h.Gender, h.TotalBeds })
                        .ToListAsync();
                    return View(assignment);
                }

                var otherAssignment = await _context.HMAssignments
                    .FirstOrDefaultAsync(a => a.EmployeeId == assignment.EmployeeId && a.IsActive && !a.IsDeleted && a.AssignmentId != id);
                if (otherAssignment != null)
                {
                    otherAssignment.IsActive = false;
                    otherAssignment.EndDate = DateTime.Now;
                    _context.Update(otherAssignment);
                    TempData["ShowAlert"] = "true";
                }

                existingAssignment.EmployeeId = assignment.EmployeeId;
                existingAssignment.HostelId = assignment.HostelId;
                existingAssignment.StartDate = assignment.StartDate;
                existingAssignment.EndDate = assignment.EndDate;
                existingAssignment.IsActive = assignment.IsActive;
                _context.Update(existingAssignment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.HMAssignments.AnyAsync(a => a.AssignmentId == id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var assignment = await _context.HMAssignments
                .FirstOrDefaultAsync(a => a.AssignmentId == id && !a.IsDeleted);
            if (assignment == null)
            {
                return NotFound();
            }

            assignment.IsDeleted = true;
            assignment.IsActive = false;
            assignment.EndDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}