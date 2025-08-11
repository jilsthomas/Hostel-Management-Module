using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added

namespace HModule.Models
{
    public class Bed
    {
        [Key]
        public int BedId { get; set; }

        [Required]
        public int HostelId { get; set; }

        [Required]
        public string BedNumber { get; set; } = null!;

        public bool IsOccupied { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        public Hostel? Hostel { get; set; }
    }
}