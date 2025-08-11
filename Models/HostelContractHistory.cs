using System;
using System.ComponentModel.DataAnnotations;
using HModule.Models; // Added


namespace HModule
{
    public class HostelContractHistory
    {
        [Key]
        public int Id { get; set; }

        public int HostelId { get; set; }

        public Hostel Hostel { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}