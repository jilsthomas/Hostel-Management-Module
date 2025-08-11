using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HModule.Models
{
    public class FamilyHostel
    {
        [Key]
        public int HostelId { get; set; }

        [Required(ErrorMessage = "Hostel name is required.")]
        [StringLength(100, ErrorMessage = "Hostel name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        public string Location { get; set; } = null!;

        [Required(ErrorMessage = "Rent amount is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Rent amount must be non-negative.")]
        public decimal RentAmount { get; set; }

        [Required(ErrorMessage = "Contract start date is required.")]
        public DateTime ContractStartDate { get; set; }

        [Required(ErrorMessage = "Contract end date is required.")]
        public DateTime ContractEndDate { get; set; }

        public byte[]? ContractDocument { get; set; }

        [Required(ErrorMessage = "Owner contact number is required.")]
        [Phone(ErrorMessage = "Invalid phone number.")]
        [StringLength(20, ErrorMessage = "Contact number cannot exceed 20 characters.")]
        public string OwnerContactNumber { get; set; } = null!;

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public virtual ICollection<ContractHistory> ContractHistories { get; set; } = new List<ContractHistory>();
    }
}