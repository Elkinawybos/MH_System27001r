using System;
using System.Linq;
using MH1_HotelCore.Data;
using MH1_HotelCore.DTOs;

namespace MH1_HotelCore.Services
{
    public class OperationalReportService
    {
        private readonly DatabaseContext _context;

        public OperationalReportService(DatabaseContext context)
        {
            _context = context;
        }

        public AttendanceSummaryDto GetAttendanceSummary(DateTime date)
        {
            var record = _context.StaffAttendances
                .FirstOrDefault(a => a.AttDate == DateOnly.FromDateTime(date));

            return new AttendanceSummaryDto
            {
                Present = record?.StaffCount ?? 0,
                Absent = 0
            };
        }

        public (decimal TodayTotal, decimal YesterdayTotal) GetDailySales(DateTime date)
        {
            decimal todayTotal = _context.PosTransactions
                .Where(t => t.TransactionDate.Date == date.Date)
                .Sum(t => (decimal?)t.TotalPrice) ?? 0m;

            decimal yesterdayTotal = _context.PosTransactions
                .Where(t => t.TransactionDate.Date == date.AddDays(-1).Date)
                .Sum(t => (decimal?)t.TotalPrice) ?? 0m;

            return (todayTotal, yesterdayTotal);
        }

        public ComplaintsSummaryDto GetComplaintsSummary(DateTime date)
        {
            var newComplaints = _context.GuestComplaints.Count(c => c.ComplaintDate.HasValue &&
                                                                    c.ComplaintDate.Value.Date == date.Date &&
                                                                    c.ResolutionStatus == "New");

            var inProgress = _context.GuestComplaints.Count(c => c.ComplaintDate.HasValue &&
                                                                 c.ComplaintDate.Value.Date == date.Date &&
                                                                 c.ResolutionStatus == "InProgress");

            var closed = _context.GuestComplaints.Count(c => c.ComplaintDate.HasValue &&
                                                             c.ComplaintDate.Value.Date == date.Date &&
                                                             c.ResolutionStatus == "Closed");

            return new ComplaintsSummaryDto
            {
                New = newComplaints,
                InProgress = inProgress,
                Closed = closed
            };
        }

        public DepartmentEfficiencyDto[] GetDepartmentEfficiency(DateTime date)
        {
            var data = _context.DailySalesSummaries
                .Where(d => d.SaleDate.HasValue && d.SaleDate.Value == DateOnly.FromDateTime(date))
                .Select(d => new DepartmentEfficiencyDto
                {
                    Name = d.ProductName ?? string.Empty,
                    Efficiency = d.TotalRevenue.HasValue ? (double)d.TotalRevenue.Value : 0
                })
                .ToArray();

            return data;
        }

        public SalesDetailDto[] GetSalesDetails(DateTime date)
        {
            var details = _context.PosTransactions
                .Where(t => t.TransactionDate.Date == date.Date)
                .GroupBy(t => new { t.ItemId, t.PaymentMethod })
                .Select(g => new SalesDetailDto
                {
                    ProductName = g.Key.ItemId.ToString(),
                    PaymentMethod = g.Key.PaymentMethod ?? string.Empty,
                    TotalRevenue = g.Sum(x => (decimal?)x.TotalPrice) ?? 0m,
                    TotalUnitsSold = g.Sum(x => (int?)x.Quantity) ?? 0
                })
                .ToArray();

            return details;
        }
    }
}
