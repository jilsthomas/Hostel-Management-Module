using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HModule.Models
{
    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class PromotionDemotionRequest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        public string UserId { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [Required(ErrorMessage = "Current designation is required.")]
        [StringLength(50, ErrorMessage = "Current designation cannot exceed 50 characters.")]
        public string CurrentDesignation { get; set; } = null!;

        [Required(ErrorMessage = "Requested designation is required.")]
        [StringLength(50, ErrorMessage = "Requested designation cannot exceed 50 characters.")]
        public string RequestedDesignation { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Request status is required.")]
        public RequestStatus Status { get; set; }

        [Required(ErrorMessage = "Request date is required.")]
        public DateTime RequestDate { get; set; }

        [StringLength(500, ErrorMessage = "Admin comment cannot exceed 500 characters.")]
        public string? AdminComment { get; set; }
    }
}