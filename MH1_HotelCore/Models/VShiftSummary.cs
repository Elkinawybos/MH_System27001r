using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class VShiftSummary
{
    public int CycleId { get; set; }

    public int EmpId { get; set; }

    public string ShiftCode { get; set; } = null!;

    public string ShiftName { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int? TotalDays { get; set; }

    public int? ActualHours { get; set; }

    public int? TotalCycleHours { get; set; }

    public string EligibilityStatus { get; set; } = null!;
}
