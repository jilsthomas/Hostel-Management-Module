using System;
using System.Collections.Generic;

namespace HModule.Models
{
    public class FamilyEmployeeDashboardViewModel
    {
        public string EmployeeName { get; set; } = "Family Employee";
        public string EmployeeId { get; set; } = "N/A";
        public string Designation { get; set; } = "N/A";
        public string Department { get; set; } = "Not assigned";
        public string SpouseName { get; set; } = "N/A";
        public string SpouseEmployeeId { get; set; } = "N/A";
        public string ProfilePicture { get; set; } // Base64 string
        public string HostelName { get; set; } = "Not assigned";
        public DateTime? CurrentHostelStartDate { get; set; }
        public int UnreadNotifications { get; set; }
        public int TotalNotifications { get; set; }
        public bool ShowMonthlyStatusAlert { get; set; }
        public string CurrentMonthlyStatus { get; set; } = "Not Submitted";
        public List<Notification> RecentNotifications { get; set; } = new List<Notification>();
        public List<HostelAssignmentViewModel> PastHostelAssignments { get; set; } = new List<HostelAssignmentViewModel>();
        public List<DesignationChangeRequestViewModel> RecentDesignationChangeRequests { get; set; } = new List<DesignationChangeRequestViewModel>();
    }

    public class HostelAssignmentViewModel
    {
        public string HostelName { get; set; } = null!;
        public string Type { get; set; } = "Family";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class DesignationChangeRequestViewModel
    {
        public int RequestId { get; set; }
        public string CurrentDesignation { get; set; } = null!;
        public string RequestedDesignation { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime RequestDate { get; set; }
        public string AdminComments { get; set; }
    }
}