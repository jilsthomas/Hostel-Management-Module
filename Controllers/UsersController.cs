using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using HModule.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace HModule.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            ILogger<UsersController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string search, string gender, string department, string role, int pageNumber = 1, int pageSize = 10)
        {
            var usersQuery = _userManager.Users
                .Where(u => !u.IsDeleted)
                .AsQueryable();
            // Apply pagination
            var paginatedUsers = usersQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Apply search filter
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                usersQuery = usersQuery.Where(u =>
                    u.EmployeeId.ToLower().Contains(search) ||
                    u.Name.ToLower().Contains(search) ||
                    u.Email.ToLower().Contains(search) ||
                    (u.Designation != null && u.Designation.ToLower().Contains(search)));
            }

            // Apply gender filter
            if (!string.IsNullOrEmpty(gender) && Enum.TryParse<Gender>(gender, out var selectedGender))
            {
                usersQuery = usersQuery.Where(u => u.Gender == selectedGender);
            }

            // Apply department filter
            if (!string.IsNullOrEmpty(department))
            {
                usersQuery = usersQuery.Where(u => u.Department == department);
            }

            // Apply role filter
            if (!string.IsNullOrEmpty(role))
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role);
                var userIdsInRole = usersInRole.Select(u => u.Id).ToList();
                usersQuery = usersQuery.Where(u => userIdsInRole.Contains(u.Id));
            }

            var users = await usersQuery.ToListAsync();
            var userViewModels = new List<UserProfileViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserProfileViewModel
                {
                    Id = user.Id,
                    EmployeeId = user.EmployeeId,
                    Name = user.Name,
                    Email = user.Email,
                    Gender = user.Gender,
                    Department = user.Department,
                    Designation = user.Designation,
                    IsMarried = user.IsMarried,
                    SpouseEmployeeId = user.SpouseEmployeeId,
                    ProfilePicture = user.ProfilePicture,
                    IsFamilyEmployee = roles.Contains("FamilyEmployee")
                });
            }

            // Pass filter options to the view
            ViewBag.Departments = await _userManager.Users
                .Where(u => !u.IsDeleted && u.Department != null)
                .Select(u => u.Department)
                .Distinct()
                .ToListAsync();
            ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            ViewBag.Search = search;
            ViewBag.Gender = gender;
            ViewBag.Department = department;
            ViewBag.Role = role;

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = usersQuery.Count();

            return View(userViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new UserCreateViewModel
            {
                DesignationOptions = await _context.Designations
                    .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                    .ToListAsync(),
                RoleOptions = await _roleManager.Roles
                    .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                    .ToListAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            // Validate Designation only for FamilyEmployee
            if (model.Role == "FamilyEmployee" && string.IsNullOrEmpty(model.Designation))
            {
                ModelState.AddModelError("Designation", "Designation is required for Family Employee role.");
            }

            if (!ModelState.IsValid)
            {
                model.DesignationOptions = await _context.Designations
                    .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                    .ToListAsync();
                model.RoleOptions = await _roleManager.Roles
                    .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                    .ToListAsync();
                return View(model);
            }

            // Check for duplicate EmployeeId
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.EmployeeId == model.EmployeeId);
            if (existingUser != null)
            {
                ModelState.AddModelError("EmployeeId", "This Employee ID is already in use.");
                model.DesignationOptions = await _context.Designations
                    .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                    .ToListAsync();
                model.RoleOptions = await _roleManager.Roles
                    .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                    .ToListAsync();
                return View(model);
            }

            // Validate Designation if provided
            if (!string.IsNullOrEmpty(model.Designation))
            {
                var designationExists = await _context.Designations.AnyAsync(d => d.Name == model.Designation);
                if (!designationExists)
                {
                    ModelState.AddModelError("Designation", "Selected designation does not exist.");
                    model.DesignationOptions = await _context.Designations
                        .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                        .ToListAsync();
                    model.RoleOptions = await _roleManager.Roles
                        .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                        .ToListAsync();
                    return View(model);
                }
            }

            // Validate SpouseEmployeeId if provided
            if (!string.IsNullOrEmpty(model.SpouseEmployeeId))
            {
                var spouseExists = await _userManager.Users.AnyAsync(u => u.EmployeeId == model.SpouseEmployeeId && !u.IsDeleted);
                if (!spouseExists)
                {
                    ModelState.AddModelError("SpouseEmployeeId", "The specified Spouse Employee ID does not exist.");
                    model.DesignationOptions = await _context.Designations
                        .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                        .ToListAsync();
                    model.RoleOptions = await _roleManager.Roles
                        .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                        .ToListAsync();
                    return View(model);
                }
            }

            var user = new User
            {
                UserName = model.EmployeeId,
                EmployeeId = model.EmployeeId,
                Name = model.Name,
                Email = model.Email,
                Gender = model.Gender,
                Department = model.Department,
                Designation = model.Designation,
                IsMarried = model.IsMarried,
                SpouseEmployeeId = model.SpouseEmployeeId,
                EmailConfirmed = true,
                LockoutEnabled = false,
                IsDeleted = false
            };

            // Set default password
            const string defaultPassword = "Mahofin@1";
            var result = await _userManager.CreateAsync(user, defaultPassword);
            if (result.Succeeded)
            {
                _logger.LogInformation("User {EmployeeId} created successfully.", model.EmployeeId);
                if (!string.IsNullOrEmpty(model.Role))
                {
                    var roleExists = await _roleManager.RoleExistsAsync(model.Role);
                    if (roleExists)
                    {
                        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
                        if (!roleResult.Succeeded)
                        {
                            _logger.LogError("Failed to assign role {Role} to user {EmployeeId}: {Errors}",
                                model.Role, model.EmployeeId, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                            ModelState.AddModelError("", $"Failed to assign role: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                            model.DesignationOptions = await _context.Designations
                                .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                                .ToListAsync();
                            model.RoleOptions = await _roleManager.Roles
                                .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                                .ToListAsync();
                            return View(model);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Role", "Selected role does not exist.");
                        model.DesignationOptions = await _context.Designations
                            .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                            .ToListAsync();
                        model.RoleOptions = await _roleManager.Roles
                            .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                            .ToListAsync();
                        return View(model);
                    }
                }
                TempData["Success"] = "User created successfully!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            model.DesignationOptions = await _context.Designations
                .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                .ToListAsync();
            model.RoleOptions = await _roleManager.Roles
                .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                .ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserEditViewModel
            {
                Id = user.Id,
                EmployeeId = user.EmployeeId,
                Name = user.Name,
                Email = user.Email,
                Gender = user.Gender,
                Department = user.Department,
                Designation = user.Designation,
                IsMarried = user.IsMarried,
                SpouseEmployeeId = user.SpouseEmployeeId,
                ProfilePicture = user.ProfilePicture,
                Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault(),
                DesignationOptions = await _context.Designations
                    .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                    .ToListAsync(),
                RoleOptions = await _roleManager.Roles
                    .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UserEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Validate Designation only for FamilyEmployee
            if (model.Role == "FamilyEmployee" && string.IsNullOrEmpty(model.Designation))
            {
                ModelState.AddModelError("Designation", "Designation is required for Family Employee role.");
            }

            if (!ModelState.IsValid)
            {
                model.DesignationOptions = await _context.Designations
                    .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                    .ToListAsync();
                model.RoleOptions = await _roleManager.Roles
                    .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                    .ToListAsync();
                return View(model);
            }

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (user == null)
            {
                return NotFound();
            }

            // Validate Designation if provided
            if (!string.IsNullOrEmpty(model.Designation))
            {
                var designationExists = await _context.Designations.AnyAsync(d => d.Name == model.Designation);
                if (!designationExists)
                {
                    ModelState.AddModelError("Designation", "Selected designation does not exist.");
                    model.DesignationOptions = await _context.Designations
                        .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                        .ToListAsync();
                    model.RoleOptions = await _roleManager.Roles
                        .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                        .ToListAsync();
                    return View(model);
                }
            }

            // Validate SpouseEmployeeId if provided
            if (!string.IsNullOrEmpty(model.SpouseEmployeeId))
            {
                var spouseExists = await _userManager.Users.AnyAsync(u => u.EmployeeId == model.SpouseEmployeeId && !u.IsDeleted);
                if (!spouseExists)
                {
                    ModelState.AddModelError("SpouseEmployeeId", "The specified Spouse Employee ID does not exist.");
                    model.DesignationOptions = await _context.Designations
                        .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                        .ToListAsync();
                    model.RoleOptions = await _roleManager.Roles
                        .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                        .ToListAsync();
                    return View(model);
                }
            }

            // Update user details
            user.Name = model.Name;
            user.Email = model.Email;
            user.Gender = model.Gender;
            user.Department = model.Department;
            user.Designation = model.Designation;
            user.IsMarried = model.IsMarried;
            user.SpouseEmployeeId = model.SpouseEmployeeId;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                model.DesignationOptions = await _context.Designations
                    .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                    .ToListAsync();
                model.RoleOptions = await _roleManager.Roles
                    .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                    .ToListAsync();
                return View(model);
            }

            // Update role
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
            }
            if (!string.IsNullOrEmpty(model.Role))
            {
                var roleExists = await _roleManager.RoleExistsAsync(model.Role);
                if (roleExists)
                {
                    await _userManager.AddToRoleAsync(user, model.Role);
                }
                else
                {
                    ModelState.AddModelError("Role", "Selected role does not exist.");
                    model.DesignationOptions = await _context.Designations
                        .Select(d => new SelectListItem { Value = d.Name, Text = d.Name })
                        .ToListAsync();
                    model.RoleOptions = await _roleManager.Roles
                        .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                        .ToListAsync();
                    return View(model);
                }
            }

            TempData["Success"] = "User updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ManageRoles(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var model = new ManageRolesViewModel
            {
                UserId = user.Id,
                UserName = user.Name,
                IsFamilyEmployee = userRoles.Contains("FamilyEmployee")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageRoles(ManageRolesViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return NotFound();
            }

            // If assigning FamilyEmployee role, ensure Designation is set
            if (model.IsFamilyEmployee && string.IsNullOrEmpty(user.Designation))
            {
                ModelState.AddModelError("IsFamilyEmployee", "User must have a valid designation to be assigned the Family Employee role.");
                return View(model);
            }

            if (model.IsFamilyEmployee)
            {
                if (!await _userManager.IsInRoleAsync(user, "FamilyEmployee"))
                {
                    var result = await _userManager.AddToRoleAsync(user, "FamilyEmployee");
                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                        return View(model);
                    }
                }
            }
            else
            {
                if (await _userManager.IsInRoleAsync(user, "FamilyEmployee"))
                {
                    var result = await _userManager.RemoveFromRoleAsync(user, "FamilyEmployee");
                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                        return View(model);
                    }
                }
            }

            TempData["Success"] = $"Roles updated for {user.Name}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ViewProfile(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    _logger.LogWarning("ViewProfile: Empty user ID provided");
                    TempData["Error"] = "User ID is required";
                    return RedirectToAction(nameof(Index));
                }

                var user = await _userManager.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

                if (user == null)
                {
                    _logger.LogWarning("ViewProfile: User with ID {UserId} not found", id);
                    TempData["Error"] = "User not found";
                    return RedirectToAction(nameof(Index));
                }

                var roles = await _userManager.GetRolesAsync(user);

                var model = new UserProfileViewModel
                {
                    Id = user.Id,
                    EmployeeId = user.EmployeeId,
                    Name = user.Name,
                    Email = user.Email,
                    Gender = user.Gender,
                    Department = user.Department,
                    Designation = user.Designation,
                    IsMarried = user.IsMarried,
                    SpouseEmployeeId = user.SpouseEmployeeId,
                    ProfilePicture = user.ProfilePicture,
                    IsFamilyEmployee = roles.Contains("FamilyEmployee")
                };

                _logger.LogInformation("Successfully loaded profile for user {UserId}", id);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading profile for user {UserId}", id);
                TempData["Error"] = "An error occurred while loading the profile";
                return RedirectToAction(nameof(Index));
            }
        }

        public class UserCreateViewModel
        {
            [Required(ErrorMessage = "Employee ID is required.")]
            [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Employee ID must be alphanumeric.")]
            public string EmployeeId { get; set; } = null!;

            [Required(ErrorMessage = "Name is required.")]
            [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
            public string Name { get; set; } = null!;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email address.")]
            public string Email { get; set; } = null!;

            [Required(ErrorMessage = "Gender is required.")]
            public Gender Gender { get; set; }

            [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters.")]
            public string? Department { get; set; }

            public string? Designation { get; set; }

            public bool? IsMarried { get; set; }

            public string? SpouseEmployeeId { get; set; }

            [Required(ErrorMessage = "Role is required.")]
            public string? Role { get; set; }

            public List<SelectListItem> DesignationOptions { get; set; } = new List<SelectListItem>();
            public List<SelectListItem> RoleOptions { get; set; } = new List<SelectListItem>();
        }

        public class UserEditViewModel
        {
            public string Id { get; set; } = null!;

            [Required(ErrorMessage = "Employee ID is required.")]
            public string EmployeeId { get; set; } = null!;

            [Required(ErrorMessage = "Name is required.")]
            [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
            public string Name { get; set; } = null!;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email address.")]
            public string Email { get; set; } = null!;

            [Required(ErrorMessage = "Gender is required.")]
            public Gender Gender { get; set; }

            [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters.")]
            public string? Department { get; set; }

            public string? Designation { get; set; }

            public bool? IsMarried { get; set; }

            public string? SpouseEmployeeId { get; set; }

            public byte[]? ProfilePicture { get; set; }

            public string? Role { get; set; }

            public List<SelectListItem> DesignationOptions { get; set; } = new List<SelectListItem>();
            public List<SelectListItem> RoleOptions { get; set; } = new List<SelectListItem>();
        }

        public class ManageRolesViewModel
        {
            [Required]
            public string UserId { get; set; } = null!;

            [Required]
            public string UserName { get; set; } = null!;

            public bool IsFamilyEmployee { get; set; }
        }

        public class UserProfileViewModel
        {
            public string Id { get; set; } = null!;
            public string EmployeeId { get; set; } = null!;
            public string Name { get; set; } = null!;
            public string Email { get; set; } = null!;
            public Gender Gender { get; set; }
            public string? Department { get; set; }
            public string? Designation { get; set; }
            public bool? IsMarried { get; set; }
            public string? SpouseEmployeeId { get; set; }
            public byte[]? ProfilePicture { get; set; }
            public bool IsFamilyEmployee { get; set; }
        }
    }
}