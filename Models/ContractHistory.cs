using System;
using System.ComponentModel.DataAnnotations;

namespace HModule.Models
{
    public class ContractHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int HostelId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public virtual FamilyHostel Hostel { get; set; } = null!;
    }
}