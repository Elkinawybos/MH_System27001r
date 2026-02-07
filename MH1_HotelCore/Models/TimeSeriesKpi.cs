using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class TimeSeriesKpi
{
    public DateOnly? KpiDate { get; set; }

    public int? TotalActions { get; set; }

    public int? AlertsCount { get; set; }

    public int? DecisionsCount { get; set; }

    public int? ActiveUsers { get; set; }

    public string? DayName { get; set; }

    public string? MonthName { get; set; }

    public string? YearValue { get; set; }
}
