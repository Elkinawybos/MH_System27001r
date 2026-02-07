using CommunityToolkit.Mvvm.Input;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using MH1_HotelCore.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace fwpf_users.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        // ✅ KPIs
        public int TotalEmployees { get; private set; }
        public int PresentToday { get; private set; }
        public int AbsentToday { get; private set; }
        public int LateToday { get; private set; }

        // ✅ Charts
        public PlotModel AttendanceTrendModel { get; private set; } = null!;
        public PlotModel DepartmentPieModel { get; private set; } = null!;
        public PlotModel LeaveTypesPieModel { get; private set; } = null!;
        public PlotModel LateTrendModel { get; private set; } = null!;

        // ✅ Table
        public ObservableCollection<HrEmp> RecentEmployees { get; private set; } = null!;

        public EmployeeDashboardViewModel()
        {
            LoadKPIs();
            LoadRecentEmployees();
            BuildAttendanceTrendChart();
            BuildDepartmentPieChart();
            BuildLeaveTypesPieChart();
            BuildLateTrendChart();
        }

        // ✅ تحميل KPIs
        private void LoadKPIs()
        {
            var db = App.DbContext;

            TotalEmployees = db.HrEmps.Count();

            PresentToday = db.HrEmployeeStatusTodays
                .Count(x => x.IsAbsent == false);

            AbsentToday = db.HrEmployeeStatusTodays
                .Count(x => x.IsAbsent == true);

            LateToday = db.HrEmployeeStatusTodays
                .Count(x => x.IsLate == true);
        }

        // ✅ تحميل آخر 10 موظفين
        private void LoadRecentEmployees()
        {
            var db = App.DbContext;

            RecentEmployees = new ObservableCollection<HrEmp>(
                db.HrEmps
                .OrderByDescending(x => x.HireDate)
                .Take(10)
                .ToList()
            );
        }

        // ✅ Chart: الحضور والغياب آخر 30 يوم
        private void BuildAttendanceTrendChart()
        {
            AttendanceTrendModel = new PlotModel { Title = "Attendance Trend" };

            var db = App.DbContext;

            var data = db.HrAtts
                .GroupBy(x => x.AttDate)
                .Select(g => new
                {
                    Date = g.Key,
                    Present = g.Count(x => x.IsAbsent == false),
                    Absent = g.Count(x => x.IsAbsent == true)
                })
                .OrderBy(x => x.Date)
                .ToList();

            var presentSeries = new LineSeries { Title = "Present", Color = OxyColors.Lime };
            var absentSeries = new LineSeries { Title = "Absent", Color = OxyColors.Red };

            foreach (var d in data)
            {
                presentSeries.Points.Add(new DataPoint(DateTimeAxis.ToDouble(d.Date.ToDateTime(TimeOnly.MinValue)), d.Present));
                absentSeries.Points.Add(new DataPoint(DateTimeAxis.ToDouble(d.Date.ToDateTime(TimeOnly.MinValue)), d.Absent));
            }

            AttendanceTrendModel.Series.Add(presentSeries);
            AttendanceTrendModel.Series.Add(absentSeries);
            AttendanceTrendModel.Axes.Add(new DateTimeAxis { Position = AxisPosition.Bottom });
        }

        // ✅ Chart: توزيع الموظفين حسب الأقسام
        private void BuildDepartmentPieChart()
        {
            DepartmentPieModel = new PlotModel { Title = "Departments" };

            var db = App.DbContext;

            var data = db.HrEmps
                .GroupBy(x => x.DeptId)
                .Select(g => new { Dept = g.Key, Count = g.Count() })
                .ToList();

            var pie = new PieSeries();

            foreach (var d in data)
                pie.Slices.Add(new PieSlice($"Dept {d.Dept}", d.Count));

            DepartmentPieModel.Series.Add(pie);
        }

        // ✅ Chart: أنواع الإجازات
        private void BuildLeaveTypesPieChart()
        {
            LeaveTypesPieModel = new PlotModel { Title = "Leave Types" };

            var db = App.DbContext;

            var data = db.HrLeaves
                .GroupBy(x => x.LeaveType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToList();

            var pie = new PieSeries();

            foreach (var d in data)
                pie.Slices.Add(new PieSlice(d.Type, d.Count));

            LeaveTypesPieModel.Series.Add(pie);
        }

        // ✅ Chart: التأخير آخر 30 يوم
        private void BuildLateTrendChart()
        {
            LateTrendModel = new PlotModel { Title = "Late Trend" };

            var db = App.DbContext;

            var data = db.HrAtts
                .GroupBy(x => x.AttDate)
                .Select(g => new { Date = g.Key, Late = g.Count(x => x.IsLate == true) })
                .OrderBy(x => x.Date)
                .ToList();

            var series = new LineSeries { Title = "Late", Color = OxyColors.Yellow };

            foreach (var d in data)
                series.Points.Add(new DataPoint(DateTimeAxis.ToDouble(d.Date.ToDateTime(TimeOnly.MinValue)), d.Late));

            LateTrendModel.Series.Add(series);
            LateTrendModel.Axes.Add(new DateTimeAxis { Position = AxisPosition.Bottom });
        }
    }
}
