using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrDailyAttendanceGap
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public DateTime? FingerLogTime { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public string? AttType { get; set; }

    public bool? IsLate { get; set; }

    public bool? IsAbsent { get; set; }
}
