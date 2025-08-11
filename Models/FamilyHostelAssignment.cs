using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HModule.Models
{
    public class FamilyHostelAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        public string UserId { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [Required(ErrorMessage = "Hostel ID is required.")]
        public int HostelId { get; set; }

        [ForeignKey("HostelId")]
        public virtual FamilyHostel Hostel { get; set; } = null!;

        [Required(ErrorMessage = "Slab amount is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Slab amount must be non-negative.")]
        public decimal SlabAmount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Employee contribution must be non-negative.")]
        public decimal EmployeeContribution { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }
    }
}