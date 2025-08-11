using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models;

namespace HModule.Models
{
    public class HostelChangeRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public int CurrentHostelId { get; set; }

        [Required]
        public int RequestedHostelId { get; set; }

        [Required]
        public string Reason { get; set; } = null!;

        [Required]
        public string Status { get; set; } = "Pending";

        public string? AdminComment { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; } = false;

        public User? User { get; set; }

        public Hostel? CurrentHostel { get; set; }

        public Hostel? RequestedHostel { get; set; }
    }
}