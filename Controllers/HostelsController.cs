using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using System;
using System.Threading.Tasks;

namespace HModule.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HostelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HostelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search, string gender, string location, string contractStatus)
        {
            var hostelsQuery = _context.HMHostels
                .Where(h => !h.IsDeleted && h.IsActive)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                hostelsQuery = hostelsQuery.Where(h =>
                    h.Name.ToLower().Contains(search) ||
                    (h.Location != null && h.Location.ToLower().Contains(search)));
            }

            // Apply gender filter
            if (!string.IsNullOrEmpty(gender) && Enum.TryParse<Gender>(gender, out var selectedGender))
            {
                hostelsQuery = hostelsQuery.Where(h => h.Gender == selectedGender);
            }

            // Apply location filter
            if (!string.IsNullOrEmpty(location))
            {
                hostelsQuery = hostelsQuery.Where(h => h.Location == location);
            }

            // Apply contract status filter
            if (!string.IsNullOrEmpty(contractStatus))
            {
                var today = DateTime.Today;
                if (contractStatus == "Active")
                {
                    hostelsQuery = hostelsQuery.Where(h => h.ContractEndDate.HasValue && h.ContractEndDate.Value >= today.AddDays(30));
                }
                else if (contractStatus == "ExpiringSoon")
                {
                    hostelsQuery = hostelsQuery.Where(h => h.ContractEndDate.HasValue && h.ContractEndDate.Value >= today && h.ContractEndDate.Value < today.AddDays(30));
                }
                else if (contractStatus == "Expired")
                {
                    hostelsQuery = hostelsQuery.Where(h => h.ContractEndDate.HasValue && h.ContractEndDate.Value < today);
                }
            }

            var hostels = await hostelsQuery.ToListAsync();

            // Pass filter options to the view
            ViewBag.Locations = await _context.HMHostels
                .Where(h => !h.IsDeleted && h.Location != null)
                .Select(h => h.Location)
                .Distinct()
                .ToListAsync();
            ViewBag.Search = search;
            ViewBag.Gender = gender;
            ViewBag.Location = location;
            ViewBag.ContractStatus = contractStatus;

            return View(hostels);
        }

        public async Task<IActionResult> Inactive(string search, string gender, string location, string contractStatus)
        {
            var hostelsQuery = _context.HMHostels
                .Where(h => !h.IsActive && !h.IsDeleted)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                hostelsQuery = hostelsQuery.Where(h =>
                    h.Name.ToLower().Contains(search) ||
                    (h.Location != null && h.Location.ToLower().Contains(search)));
            }

            // Apply gender filter
            if (!string.IsNullOrEmpty(gender) && Enum.TryParse<Gender>(gender, out var selectedGender))
            {
                hostelsQuery = hostelsQuery.Where(h => h.Gender == selectedGender);
            }

            // Apply location filter
            if (!string.IsNullOrEmpty(location))
            {
                hostelsQuery = hostelsQuery.Where(h => h.Location == location);
            }

            // Apply contract status filter
            if (!string.IsNullOrEmpty(contractStatus) && contractStatus == "Expired")
            {
                var today = DateTime.Today;
                hostelsQuery = hostelsQuery.Where(h => h.ContractEndDate.HasValue && h.ContractEndDate.Value < today);
            }

            var hostels = await hostelsQuery.ToListAsync();

            // Pass filter options to the view
            ViewBag.Locations = await _context.HMHostels
                .Where(h => !h.IsDeleted && h.Location != null)
                .Select(h => h.Location)
                .Distinct()
                .ToListAsync();
            ViewBag.Search = search;
            ViewBag.Gender = gender;
            ViewBag.Location = location;
            ViewBag.ContractStatus = contractStatus;

            return View(hostels);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Gender,Location,TotalBeds,ContractStartDate,ContractEndDate,OwnerContactNumber")] Hostel hostel, IFormFile? contractFile)
        {
            if (!ModelState.IsValid)
            {
                return View(hostel);
            }

            if (hostel.TotalBeds <= 0)
            {
                ModelState.AddModelError("TotalBeds", "Total capacity must be greater than zero.");
                return View(hostel);
            }

            if (contractFile != null && contractFile.Length > 0)
            {
                if (contractFile.Length > 5 * 1024 * 1024) // 5MB limit
                {
                    ModelState.AddModelError("contractFile", "File size must not exceed 5MB.");
                    return View(hostel);
                }

                using var memoryStream = new MemoryStream();
                await contractFile.CopyToAsync(memoryStream);
                hostel.ContractDocument = memoryStream.ToArray();
                hostel.DocumentName = contractFile.FileName;
                hostel.ContentType = contractFile.ContentType;
            }

            hostel.IsDeleted = false;
            hostel.IsActive = true;
            _context.HMHostels.Add(hostel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == id && !h.IsDeleted);
            if (hostel == null)
            {
                return NotFound();
            }

            return View(hostel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HostelId,Name,Gender,Location,TotalBeds,ContractStartDate,ContractEndDate,OwnerContactNumber")] Hostel hostel, IFormFile? contractFile)
        {
            if (id != hostel.HostelId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(hostel);
            }

            if (hostel.TotalBeds <= 0)
            {
                ModelState.AddModelError("TotalBeds", "Total capacity must be greater than zero.");
                return View(hostel);
            }

            try
            {
                var existingHostel = await _context.HMHostels
                    .FirstOrDefaultAsync(h => h.HostelId == id && !h.IsDeleted);
                if (existingHostel == null)
                {
                    return NotFound();
                }

                var activeAssignments = await _context.HMAssignments
                    .CountAsync(a => a.HostelId == id && a.IsActive && !a.IsDeleted);
                if (hostel.TotalBeds < activeAssignments)
                {
                    ModelState.AddModelError("TotalBeds", $"Cannot reduce capacity below {activeAssignments} (current active assignments).");
                    return View(hostel);
                }

                existingHostel.Name = hostel.Name;
                existingHostel.Gender = hostel.Gender;
                existingHostel.Location = hostel.Location;
                existingHostel.TotalBeds = hostel.TotalBeds;
                existingHostel.ContractStartDate = hostel.ContractStartDate;
                existingHostel.ContractEndDate = hostel.ContractEndDate;
                existingHostel.OwnerContactNumber = hostel.OwnerContactNumber;

                if (contractFile != null && contractFile.Length > 0)
                {
                    if (contractFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("contractFile", "File size must not exceed 5MB.");
                        return View(hostel);
                    }

                    using var memoryStream = new MemoryStream();
                    await contractFile.CopyToAsync(memoryStream);
                    existingHostel.ContractDocument = memoryStream.ToArray();
                    existingHostel.DocumentName = contractFile.FileName;
                    existingHostel.ContentType = contractFile.ContentType;
                }

                _context.Update(existingHostel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.HMHostels.AnyAsync(h => h.HostelId == hostel.HostelId))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hostel = await _context.HMHostels
                .Include(h => h.ContractHistory)
                .FirstOrDefaultAsync(h => h.HostelId == id && !h.IsDeleted);
            if (hostel == null)
            {
                return NotFound();
            }

            return View(hostel);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadContract(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == id && !h.IsDeleted);
            if (hostel == null || hostel.ContractDocument == null || string.IsNullOrEmpty(hostel.DocumentName))
            {
                return NotFound("No contract document found.");
            }

            return File(hostel.ContractDocument, hostel.ContentType ?? "application/octet-stream", hostel.DocumentName);
        }

        [HttpGet]
        public async Task<IActionResult> ViewContract(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == id && !h.IsDeleted);
            if (hostel == null || hostel.ContractDocument == null || string.IsNullOrEmpty(hostel.DocumentName))
            {
                return NotFound("No contract document found.");
            }

            return File(hostel.ContractDocument, hostel.ContentType ?? "application/octet-stream");
        }

        [HttpGet]
        public async Task<IActionResult> RenewContract(int id)
        {
            var hostel = await _context.HMHostels.FindAsync(id);
            if (hostel == null)
            {
                return NotFound();
            }

            var model = new RenewContractViewModel
            {
                HostelId = hostel.HostelId,
                HostelName = hostel.Name,
                PreviousEndDate = hostel.ContractEndDate,
                StartDate = hostel.ContractEndDate?.AddDays(1) ?? DateTime.Today,
                EndDate = hostel.ContractEndDate?.AddYears(1) ?? DateTime.Today.AddYears(1)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RenewContract(RenewContractViewModel model)
        {
            // Validate EndDate > StartDate
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError("EndDate", "The new end date must be after the new start date.");
            }

            if (!ModelState.IsValid)
            {
                // Log and display validation errors
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Validation error: {error}");
                    ModelState.AddModelError("", error);
                }
                return View(model);
            }

            var hostel = await _context.HMHostels.FindAsync(model.HostelId);
            if (hostel == null)
            {
                ModelState.AddModelError("", "Hostel not found.");
                return View(model);
            }

            // Save history
            if (hostel.ContractStartDate.HasValue && hostel.ContractEndDate.HasValue)
            {
                _context.HostelContractHistories.Add(new HostelContractHistory
                {
                    HostelId = hostel.HostelId,
                    StartDate = hostel.ContractStartDate.Value,
                    EndDate = hostel.ContractEndDate.Value,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Update contract
            hostel.ContractStartDate = model.StartDate;
            hostel.ContractEndDate = model.EndDate;
            hostel.IsActive = true;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                ModelState.AddModelError("", $"An error occurred while saving: {ex.Message}");
                return View(model);
            }

            TempData["Success"] = "Contract renewed successfully";
            return RedirectToAction(nameof(Details), new { id = hostel.HostelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkInactive(int id)
        {
            var hostel = await _context.HMHostels
                .FirstOrDefaultAsync(h => h.HostelId == id && !h.IsDeleted && h.IsActive);
            if (hostel == null)
            {
                return NotFound();
            }

            hostel.IsActive = false;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hostel marked as inactive.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}