using System;
using System.ComponentModel.DataAnnotations;

namespace HModule.Models
{
    public class RenewContractViewModel
    {
        [Required]
        public int HostelId { get; set; }

        [Required]
        public string HostelName { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public DateTime? PreviousEndDate { get; set; }
    }
}