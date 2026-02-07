using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace fwpf_users.ViewModels
{
    public class FingerprintLogsViewModel
    {
        private readonly DatabaseContext _db = App.DbContext;

        // ✅ الفلاتر
        public ObservableCollection<string> SearchLevels { get; set; } =
            new() { "موظف", "قسم", "فندق", "كل الموظفين" };

        public string SelectedSearchLevel { get; set; } = "موظف";

        public ObservableCollection<object> EntityList { get; set; } = new();
        public object? SelectedEntity { get; set; }

        // ✅ الأجهزة
        public ObservableCollection<HrFingerprintSetting> Devices { get; set; } = new();
        public HrFingerprintSetting? SelectedDevice { get; set; }

        public ObservableCollection<string> QueryTypes { get; set; } =
            new() { "آخر بصمة", "آخر 24 ساعة", "ملخص الأيام (IN/OUT)" };

        public string SelectedQueryType { get; set; } = "آخر بصمة";

        public DateTime FromDate { get; set; } = DateTime.Today;
        public DateTime ToDate { get; set; } = DateTime.Today;

        public string FromTime { get; set; } = "00:00";
        public string ToTime { get; set; } = "23:59";

        // ✅ النتائج
        public ObservableCollection<object> Results { get; set; } = new();

        public FingerprintLogsViewModel()
        {
            LoadDevices();
            LoadEntities();
        }

        private void LoadDevices()
        {
            Devices.Clear();
            foreach (var d in _db.HrFingerprintSettings.AsNoTracking())
                Devices.Add(d);
        }

        private void LoadEntities()
        {
            EntityList.Clear();

            if (SelectedSearchLevel == "موظف")
            {
                foreach (var emp in _db.HrEmps.AsNoTracking())
                    EntityList.Add(emp);
            }
            else if (SelectedSearchLevel == "قسم")
            {
                foreach (var dept in _db.Departments.AsNoTracking())
                    EntityList.Add(dept);
            }
            else if (SelectedSearchLevel == "فندق")
            {
                foreach (var h in _db.Hotels.AsNoTracking())
                    EntityList.Add(h);
            }
        }

        // ✅ تنفيذ البحث
        public async Task ExecuteSearchAsync()
        {
            Results.Clear();

            if (SelectedQueryType == "آخر بصمة")
                await LoadLatestLogAsync();

            else if (SelectedQueryType == "آخر 24 ساعة")
                await LoadLast24HoursAsync();

            else if (SelectedQueryType == "ملخص الأيام (IN/OUT)")
                await LoadDailySummaryAsync();
        }

        // ✅ 1) آخر بصمة
        private async Task LoadLatestLogAsync()
        {
            var query = _db.HrLatestLogPerEmps.AsNoTracking().AsQueryable();

            if (SelectedSearchLevel == "موظف" && SelectedEntity is HrEmp emp)
                query = query.Where(x => x.EmpId == emp.EmpId);

            if (SelectedSearchLevel == "قسم" && SelectedEntity is Department dept)
                query = query.Where(x => x.DeptId == dept.DeptId);

            foreach (var row in await query.ToListAsync())
                Results.Add(row);
        }

        // ✅ 2) آخر 24 ساعة
        private async Task LoadLast24HoursAsync()
        {
            DateTime from = DateTime.Now.AddHours(-24);

            var query = _db.HrFingerprintLogs
                .Where(x => x.LogTime >= from)
                .AsNoTracking()
                .AsQueryable();

            if (SelectedSearchLevel == "موظف" && SelectedEntity is HrEmp emp)
                query = query.Where(x => x.EmpNo == emp.EmpId.ToString());

            if (SelectedDevice is not null)
                query = query.Where(x => x.DeviceIp == SelectedDevice.DeviceIp);

            foreach (var row in await query.OrderBy(x => x.LogTime).ToListAsync())
                Results.Add(row);
        }

        // ✅ 3) ملخص الأيام (IN/OUT)
        private async Task LoadDailySummaryAsync()
        {
            DateTime from = FromDate.Date;
            DateTime to = ToDate.Date;

            var employees = _db.HrEmps.AsQueryable();

            if (SelectedSearchLevel == "موظف" && SelectedEntity is HrEmp selectedEmp)
                employees = employees.Where(x => x.EmpId == selectedEmp.EmpId);

            if (SelectedSearchLevel == "قسم" && SelectedEntity is Department dept)
                employees = employees.Where(x => x.DeptId == dept.DeptId);

            // ✅ ربط الموظف بالفندق عن طريق القسم
            if (SelectedSearchLevel == "فندق" && SelectedEntity is Hotel hotel)
                employees = employees.Where(x => _db.Departments
                                                    .Any(d => d.DeptId == x.DeptId && d.HotelId == hotel.HotelId));

            foreach (var emp in await employees.ToListAsync())
            {
                for (var day = from; day <= to; day = day.AddDays(1))
                {
                    var logs = await _db.HrFingerprintLogs
                        .Where(x => x.EmpNo == emp.EmpId.ToString() && x.LogTime.Date == day)
                        .OrderBy(x => x.LogTime)
                        .ToListAsync();

                    var result = AttendanceEngine.CalculateDay(emp, day, logs);
                    Results.Add(result);
                }
            }
        }
    }

    // ✅ Attendance Engine
    public static class AttendanceEngine
    {
        public static DailyAttendanceResult CalculateDay(HrEmp emp, DateTime date, List<HrFingerprintLog> logs)
        {
            if (logs.Count == 0)
            {
                return new DailyAttendanceResult
                {
                    EmpID = emp.EmpId,
                    FullName = emp.FullName,
                    Date = date,
                    Status = "غياب",
                    Hours = 0
                };
            }

            var first = logs.First().LogTime;
            var last = logs.Last().LogTime;

            double hours = (last - first).TotalHours;

            return new DailyAttendanceResult
            {
                EmpID = emp.EmpId,
                FullName = emp.FullName,
                Date = date,
                InTime = first,
                OutTime = logs.Count > 1 ? last : null,
                Hours = Math.Round(hours, 2),
                Status = hours >= 7 ? "يوم كامل" : "ناقص"
            };
        }
    }

    // ✅ نموذج نتيجة اليوم
    public class DailyAttendanceResult
    {
        public int EmpID { get; set; }
        public string FullName { get; set; } = "";
        public DateTime Date { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double Hours { get; set; }
        public string Status { get; set; } = "";
    }
}
