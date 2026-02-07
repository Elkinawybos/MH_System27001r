using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrEmployeeStatusToday
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int DeptId { get; set; }

    public string? JobTitle { get; set; }

    public DateTime? LastFingerLog { get; set; }

    public DateOnly? AttDate { get; set; }

    public string? AttType { get; set; }

    public bool? IsLate { get; set; }

    public bool? IsAbsent { get; set; }

    public DateOnly? EvalMonth { get; set; }

    public decimal? Score { get; set; }

    public string? Result { get; set; }

    public string? LeaveType { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? LeaveStatus { get; set; }
}
