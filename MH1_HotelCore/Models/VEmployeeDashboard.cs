using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class VEmployeeDashboard
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int DeptId { get; set; }

    public string? JobTitle { get; set; }

    public string? DeptName { get; set; }

    public int AttendanceLast30Days { get; set; }

    public int LateCountLast30Days { get; set; }

    public decimal RemainingLeaveBalance { get; set; }

    public string PerformanceStatus { get; set; } = null!;

    public string CurrentStatus { get; set; } = null!;
}
