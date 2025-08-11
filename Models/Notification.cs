using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added

namespace HModule.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public string Message { get; set; } = null!;

        [Required]
        public string Type { get; set; } = null!;

        public bool IsRead { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        public User? User { get; set; }
    }
}