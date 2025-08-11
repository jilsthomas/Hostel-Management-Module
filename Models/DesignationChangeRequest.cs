using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HModule.Models
{
    public class DesignationChangeRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [Required]
        public string CurrentDesignation { get; set; } = null!;

        [Required]
        public string RequestedDesignation { get; set; } = null!;

        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        [Required]
        public DateTime RequestDate { get; set; }

        public DateTime? ActionDate { get; set; }

        public string? AdminComments { get; set; }

        public bool IsDeleted { get; set; }
    }
}