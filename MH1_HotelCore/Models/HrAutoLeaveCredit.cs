using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrAutoLeaveCredit
{
    public int CreditId { get; set; }

    public int EmpId { get; set; }

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public int WorkDaysCount { get; set; }

    public int AutoLeaveDays { get; set; }

    public int? CycleId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
