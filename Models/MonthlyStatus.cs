using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added

namespace HModule.Models
{
    public class MonthlyStatus
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [Required]
        public int HostelId { get; set; }

        [Required]
        public string MonthYear { get; set; } = null!;

        [Required]
        public string Status { get; set; } = null!;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        public User? User { get; set; }

        public Hostel? Hostel { get; set; }
    }
}