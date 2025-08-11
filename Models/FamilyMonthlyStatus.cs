using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models;

namespace HModule.Models
{
    public class FamilyMonthlyStatus
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [Required]
        public int FamilyHostelId { get; set; }

        [Required]
        public string MonthYear { get; set; } = null!;

        [Required]
        public string Status { get; set; } = null!;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        public User? User { get; set; }

        public FamilyHostel? FamilyHostel { get; set; }
    }
}