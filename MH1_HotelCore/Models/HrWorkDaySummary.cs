using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrWorkDaySummary
{
    public int SummaryId { get; set; }

    public int EmpId { get; set; }

    public DateOnly WorkDate { get; set; }

    public int TotalMinutes { get; set; }

    public bool IsComplete { get; set; }

    public int? CycleId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
