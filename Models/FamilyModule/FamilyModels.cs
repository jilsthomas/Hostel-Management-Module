using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HModule.Models.FamilyModule
{
    public class FMHostel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Location { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Rent amount must be non-negative.")]
        public decimal RentAmount { get; set; }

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

        public List<FMContractHistory> ContractHistories { get; set; } = new();
    }

    public class FMUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!; // FK to HMUsers.Id

        [Required]
        public string Designation { get; set; } = null!;

        [Required]
        public bool IsMarried { get; set; }

        public string? SpouseEmployeeId { get; set; }

        [Required]
        public decimal SlabAmount { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public User? User { get; set; }
    }

    public class FMAssignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FMUserId { get; set; }

        [Required]
        public int FMHostelId { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;

        public DateTime? EndDate { get; set; }

        [Required]
        public decimal RentAmount { get; set; }

        [Required]
        public decimal CompanyContribution { get; set; }

        [Required]
        public decimal EmployeeContribution { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public FMUser? FMUser { get; set; }

        public FMHostel? FMHostel { get; set; }
    }

    public class FMMonthlyStatus
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FMUserId { get; set; }

        [Required]
        public int FMHostelId { get; set; }

        [Required]
        public string MonthYear { get; set; } = null!;

        [Required]
        public string Status { get; set; } = null!;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        public FMUser? FMUser { get; set; }

        public FMHostel? FMHostel { get; set; }
    }

   

    public class FMContractHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FMHostelId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public FMHostel? FMHostel { get; set; }
    }
}