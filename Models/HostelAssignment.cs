using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added

namespace HModule.Models
{
    public class HostelAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [Required]
        public int HostelId { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public User? User { get; set; }

        public Hostel? Hostel { get; set; }
    }
}