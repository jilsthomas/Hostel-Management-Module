using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HModule.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClosedXML.Excel;
using System.IO;

namespace HModule.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FamilyHostelReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FamilyHostelReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string year = null, string month = null)
        {
            // Prepare filter dropdowns
            ViewBag.Years = new List<SelectListItem> { new SelectListItem { Value = "", Text = "All Years" } }
                .Concat(Enumerable.Range(2020, DateTime.Today.Year - 2019)
                .Select(y => new SelectListItem { Value = y.ToString(), Text = y.ToString() }))
                .ToList();
            ViewBag.Months = new List<SelectListItem> { new SelectListItem { Value = "", Text = "All Months" } }
                .Concat(Enumerable.Range(1, 12)
                .Select(m => new SelectListItem
                {
                    Value = m.ToString(),
                    Text = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m)
                }))
                .ToList();

            // Store current filter values
            ViewBag.Year = year;
            ViewBag.Month = month;

            // Build query
            var query = _context.FamilyHostelAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .Where(a => !a.IsDeleted);

            // Apply filters
            if (!string.IsNullOrEmpty(year) && int.TryParse(year, out int selectedYear))
            {
                query = query.Where(a => a.StartDate.Year == selectedYear || (a.EndDate != null && a.EndDate.Value.Year == selectedYear));

                if (!string.IsNullOrEmpty(month) && int.TryParse(month, out int selectedMonth))
                {
                    var startDate = new DateTime(selectedYear, selectedMonth, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    query = query.Where(a => a.StartDate <= endDate && (a.EndDate == null || a.EndDate >= startDate));
                }
            }
            else if (!string.IsNullOrEmpty(month) && int.TryParse(month, out int selectedMonth))
            {
                query = query.Where(a => a.StartDate.Month == selectedMonth || (a.EndDate != null && a.EndDate.Value.Month == selectedMonth));
            }

            // Execute query
            var assignments = await query.Select(a => new FamilyHostelReportViewModel
            {
                AssignmentId = a.AssignmentId,
                EmployeeName = a.User.Name,
                EmployeeId = a.User.EmployeeId,
                SpouseName = _context.Users
                    .Where(u => u.EmployeeId == a.User.SpouseEmployeeId && !u.IsDeleted)
                    .Select(u => u.Name)
                    .FirstOrDefault(),
                SpouseEmployeeId = a.User.SpouseEmployeeId,
                HostelName = a.Hostel.Name,
                Location = a.Hostel.Location,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                IsActive = a.IsActive,
                RentAmount = a.Hostel.RentAmount,
                SlabAmount = a.SlabAmount,
                EmployeeContribution = a.EmployeeContribution
            }).ToListAsync();

            return View(assignments);
        }

        [HttpGet]
        public async Task<IActionResult> ExportExcel(string year = null, string month = null)
        {
            var query = _context.FamilyHostelAssignments
                .Include(a => a.User)
                .Include(a => a.Hostel)
                .Where(a => !a.IsDeleted);

            if (!string.IsNullOrEmpty(year) && int.TryParse(year, out int selectedYear))
            {
                query = query.Where(a => a.StartDate.Year == selectedYear || (a.EndDate != null && a.EndDate.Value.Year == selectedYear));

                if (!string.IsNullOrEmpty(month) && int.TryParse(month, out int selectedMonth))
                {
                    var startDate = new DateTime(selectedYear, selectedMonth, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    query = query.Where(a => a.StartDate <= endDate && (a.EndDate == null || a.EndDate >= startDate));
                }
            }
            else if (!string.IsNullOrEmpty(month) && int.TryParse(month, out int selectedMonth))
            {
                query = query.Where(a => a.StartDate.Month == selectedMonth || (a.EndDate != null && a.EndDate.Value.Month == selectedMonth));
            }

            var assignments = await query.Select(a => new FamilyHostelReportViewModel
            {
                AssignmentId = a.AssignmentId,
                EmployeeName = a.User.Name,
                EmployeeId = a.User.EmployeeId,
                SpouseName = _context.Users
                    .Where(u => u.EmployeeId == a.User.SpouseEmployeeId && !u.IsDeleted)
                    .Select(u => u.Name)
                    .FirstOrDefault(),
                SpouseEmployeeId = a.User.SpouseEmployeeId,
                HostelName = a.Hostel.Name,
                Location = a.Hostel.Location,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                IsActive = a.IsActive,
                RentAmount = a.Hostel.RentAmount,
                SlabAmount = a.SlabAmount,
                EmployeeContribution = a.EmployeeContribution
            }).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Family Hostel Report");

            string reportTitle = !string.IsNullOrEmpty(year) && !string.IsNullOrEmpty(month) && int.TryParse(month, out int m)
                ? $"Family Hostel Assignments - {System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m)} {year}"
                : !string.IsNullOrEmpty(year)
                    ? $"Family Hostel Assignments - {year}"
                    : !string.IsNullOrEmpty(month) && int.TryParse(month, out int m2)
                        ? $"Family Hostel Assignments - {System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m2)}"
                        : "Family Hostel Assignments - All Records";

            worksheet.Cell(1, 1).Value = reportTitle;
            worksheet.Range("A1:M1").Merge().Style.Font.Bold = true;

            worksheet.Cell(2, 1).Value = "ID";
            worksheet.Cell(2, 2).Value = "Employee Name";
            worksheet.Cell(2, 3).Value = "Employee ID";
            worksheet.Cell(2, 4).Value = "Spouse Name";
            worksheet.Cell(2, 5).Value = "Spouse Employee ID";
            worksheet.Cell(2, 6).Value = "Hostel";
            worksheet.Cell(2, 7).Value = "Location";
            worksheet.Cell(2, 8).Value = "Start Date";
            worksheet.Cell(2, 9).Value = "End Date";
            worksheet.Cell(2, 10).Value = "Rent Amount";
            worksheet.Cell(2, 11).Value = "Slab Amount";
            worksheet.Cell(2, 12).Value = "Employee Contribution";
            worksheet.Cell(2, 13).Value = "Status";
            worksheet.Range("A2:M2").Style.Font.Bold = true;

            for (int i = 0; i < assignments.Count; i++)
            {
                var item = assignments[i];
                worksheet.Cell(i + 3, 1).Value = item.AssignmentId;
                worksheet.Cell(i + 3, 2).Value = item.EmployeeName;
                worksheet.Cell(i + 3, 3).Value = item.EmployeeId;
                worksheet.Cell(i + 3, 4).Value = item.SpouseName ?? "-";
                worksheet.Cell(i + 3, 5).Value = item.SpouseEmployeeId ?? "-";
                worksheet.Cell(i + 3, 6).Value = item.HostelName;
                worksheet.Cell(i + 3, 7).Value = item.Location;
                worksheet.Cell(i + 3, 8).Value = item.StartDate.ToString("dd-MMM-yyyy");
                worksheet.Cell(i + 3, 9).Value = item.EndDate.HasValue ? item.EndDate.Value.ToString("dd-MMM-yyyy") : "-";
                worksheet.Cell(i + 3, 10).Value = item.RentAmount;
                worksheet.Cell(i + 3, 11).Value = item.SlabAmount;
                worksheet.Cell(i + 3, 12).Value = item.EmployeeContribution;
                worksheet.Cell(i + 3, 13).Value = item.IsActive ? "Active" : "Inactive";
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            string fileName = !string.IsNullOrEmpty(year) && !string.IsNullOrEmpty(month)
                ? $"FamilyHostelReport_{year}_{month}.xlsx"
                : $"FamilyHostelReport_AllRecords.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }

    public class FamilyHostelReportViewModel
    {
        public int AssignmentId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string? SpouseName { get; set; }
        public string? SpouseEmployeeId { get; set; }
        public string HostelName { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public decimal RentAmount { get; set; }
        public decimal SlabAmount { get; set; }
        public decimal EmployeeContribution { get; set; }
    }
}