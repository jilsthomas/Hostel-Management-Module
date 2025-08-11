using System;

namespace HModule.Models
{
    public class FamilyMonthlyStatusViewModel
    {
        public int StatusId { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string FamilyHostelName { get; set; }
        public string MonthYear { get; set; }
        public string Status { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsAssignmentActive { get; set; } // New property to track assignment status
    }
}