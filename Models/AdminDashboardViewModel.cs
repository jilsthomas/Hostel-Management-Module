using System;
using System.Collections.Generic;

namespace HModule.Models
{
    public class AdminDashboardViewModel
    {
        public string AdminName { get; set; } = "Admin";
        public int TotalHostels { get; set; }
        public int TotalEmployees { get; set; }
        public int PendingMaintenanceRequests { get; set; }
        public int TotalVacancies { get; set; }
        public List<MaintenanceRequest> RecentMaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public List<Hostel> ExpiringContracts { get; set; } = new List<Hostel>();
        public List<HostelOccupancy> HostelOccupancies { get; set; } = new List<HostelOccupancy>();
    }

    public class HostelOccupancy
    {
        public string Name { get; set; }
        public int OccupancyRate { get; set; }
    }
}