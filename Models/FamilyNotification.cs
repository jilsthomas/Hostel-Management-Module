using HModule.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace HModule
{
    public class FamilyNotification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public string Message { get; set; } = null!;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        // Navigation property
        public User User { get; set; } = null!;
    }
}