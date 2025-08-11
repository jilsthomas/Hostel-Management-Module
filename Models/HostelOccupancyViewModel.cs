using System.Collections.Generic;
using HModule.Models;

namespace HModule.Models
{
    public class HostelOccupancyViewModel
    {
        public IEnumerable<Hostel> Hostels { get; set; } = new List<Hostel>();
        public int SelectedHostelId { get; set; }
        public string HostelName { get; set; } = string.Empty;
        public int OccupiedBeds { get; set; }
        public int TotalBeds { get; set; }
        public IEnumerable<HostelAssignment> Occupants { get; set; } = new List<HostelAssignment>();
    }
}