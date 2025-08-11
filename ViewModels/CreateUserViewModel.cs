using System.ComponentModel.DataAnnotations;
using HModule.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HModule.ViewModels
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Employee ID is required.")]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Employee ID must be alphanumeric.")]
        public string EmployeeId { get; set; } = null!;

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = null!;

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string? PhoneNumber { get; set; }

        [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters.")]
        public string? Department { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public string Designation { get; set; } = null!;

        [Required(ErrorMessage = "Marital status is required.")]
        public bool IsMarried { get; set; }

        public string? SpouseEmployeeId { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        public string Role { get; set; } = null!;

        // For dropdowns
        public List<SelectListItem> DesignationOptions { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> RoleOptions { get; set; } = new List<SelectListItem> {
            new SelectListItem { Value = "Admin", Text = "Admin" },
            new SelectListItem { Value = "Employee", Text = "Employee" },
            new SelectListItem { Value = "FamilyEmployee", Text = "Family Employee" }
        };
    }
}