using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HModule.Models
{
    public enum Gender
    {
        Male,
        Female,
        Other
    }

    public class User : IdentityUser
    {
        [Required(ErrorMessage = "Employee ID is required.")]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Employee ID must be alphanumeric.")]
        public string EmployeeId { get; set; } = null!;

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string? PhoneNumber { get; set; }

        [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters.")]
        public string? Department { get; set; }

        [StringLength(50, ErrorMessage = "Designation cannot exceed 50 characters.")]
        public string? Designation { get; set; } // Make sure this exists

        public bool? IsMarried { get; set; }

        public string? SpouseEmployeeId { get; set; }

        public byte[]? ProfilePicture { get; set; }

        [Required]
        public bool IsDeleted { get; set; }
    }
}