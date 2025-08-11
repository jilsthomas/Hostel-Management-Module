using System;
using System.Collections.Generic;

namespace HModule.Models
{
    public class EmployeeDashboardViewModel
    {
        public string EmployeeName { get; set; } = "Employee";
        public string EmployeeId { get; set; } = "N/A";
        public string HostelName { get; set; } = "Not assigned";
        public string ProfilePicture { get; set; } // Base64 string
        public int UnreadNotifications { get; set; }
        public int PendingMaintenanceRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int HostelVacancies { get; set; }
        public List<Notification> RecentNotifications { get; set; } = new List<Notification>();
        public List<MaintenanceRequest> RecentMaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public List<MaintenanceRequest> AllMaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public List<Notification> AllNotifications { get; set; } = new List<Notification>();
        public object MaintenanceChartData { get; set; } = new { Pending = 0, InProgress = 0, Completed = 0, Rejected = 0 };
        public object NotificationChartData { get; set; } = new { Labels = new string[0], UnreadData = new int[0], ReadData = new int[0] };
    }
}