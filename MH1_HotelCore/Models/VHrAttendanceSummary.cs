using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class VHrAttendanceSummary
{
    public int EmpId { get; set; }

    public string FullName { get; set; } = null!;

    public int? CountedDays { get; set; }

    public int? RealAbsenceDays { get; set; }

    public int? TotalHours { get; set; }

    public int? ExcludedDays { get; set; }

    public int? EligibleLeaveDays { get; set; }
}
