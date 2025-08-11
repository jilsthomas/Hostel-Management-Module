using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added

namespace HModule.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int MaintenanceId { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public int HostelId { get; set; }

        [Required]
        public string IssueType { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        public string ResolutionStatus { get; set; } = "Pending";

        public string? AdminComment { get; set; }

        public DateTime? ResolvedDate { get; set; }

        public bool IsDeleted { get; set; } = false;

        public User? User { get; set; }

        public Hostel? Hostel { get; set; }
    }
}