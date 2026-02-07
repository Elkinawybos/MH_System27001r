using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class DailySummary
{
    public DateOnly AggDate { get; set; }

    public int? TotalEmployees { get; set; }

    public int? PresentCount { get; set; }

    public int? AbsentCount { get; set; }

    public int? LateCount { get; set; }

    public decimal? TotalRevenue { get; set; }

    public int? PendingComplaints { get; set; }

    public int? ResolvedComplaints { get; set; }

    public DateTime? LastUpdated { get; set; }
}
