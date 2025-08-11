using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using HModule; // Adjusted namespace
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace HModule.Controllers
{
    public class FamilyHostelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FamilyHostelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hostels = await _context.FamilyHostels
                .Where(h => !h.IsDeleted)
                .ToListAsync();
            return View(hostels);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FamilyHostel hostel, IFormFile? contractDocument)
        {
            ModelState.Remove("ContractDocument");

            if (ModelState.IsValid)
            {
                if (contractDocument != null && contractDocument.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await contractDocument.CopyToAsync(memoryStream);
                        hostel.ContractDocument = memoryStream.ToArray();
                    }
                }

                hostel.IsActive = true;
                hostel.IsDeleted = false;
                _context.Add(hostel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Log validation errors
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(hostel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hostel = await _context.FamilyHostels.FindAsync(id);
            if (hostel == null)
            {
                return NotFound();
            }
            return View(hostel);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hostel = await _context.FamilyHostels
                .FirstOrDefaultAsync(m => m.HostelId == id && !m.IsDeleted);
            if (hostel == null)
            {
                return NotFound();
            }

            return View(hostel);
        }

        public async Task<IActionResult> DownloadContractDocument(int id)
        {
            var hostel = await _context.FamilyHostels.FindAsync(id);
            if (hostel == null || hostel.ContractDocument == null)
            {
                return NotFound();
            }

            return File(hostel.ContractDocument, "application/pdf", $"Contract_{hostel.Name}.pdf");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FamilyHostel hostel, IFormFile? contractDocument)
        {
            if (id != hostel.HostelId)
            {
                return NotFound();
            }

            ModelState.Remove("ContractDocument");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingHostel = await _context.FamilyHostels.AsNoTracking().FirstOrDefaultAsync(h => h.HostelId == id);
                    if (existingHostel == null)
                    {
                        return NotFound();
                    }

                    if (contractDocument != null && contractDocument.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await contractDocument.CopyToAsync(memoryStream);
                            hostel.ContractDocument = memoryStream.ToArray();
                        }
                    }
                    else
                    {
                        hostel.ContractDocument = existingHostel.ContractDocument;
                    }

                    _context.Update(hostel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FamilyHostelExists(hostel.HostelId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(hostel);
        }

        private bool FamilyHostelExists(int id)
        {
            return _context.FamilyHostels.Any(e => e.HostelId == id);
        }
    }
}