using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added

namespace HModule.Models
{
    public class Hostel
    {
        [Key]
        public int HostelId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Location { get; set; } = null!;

        public int TotalBeds { get; set; }

        [Required]
        public Gender Gender { get; set; }

        public DateTime? ContractStartDate { get; set; }

        public DateTime? ContractEndDate { get; set; }

        public byte[]? ContractDocument { get; set; }

        public string? DocumentName { get; set; }

        public string? ContentType { get; set; }

        public string? OwnerContactNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public List<HostelContractHistory> ContractHistory { get; set; } = new();
    }
}