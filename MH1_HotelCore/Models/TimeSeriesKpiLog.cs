using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class TimeSeriesKpiLog
{
    public int KpiId { get; set; }

    public int RoleId { get; set; }

    public string KpiCode { get; set; } = null!;

    public string KpiName { get; set; } = null!;

    public decimal KpiValue { get; set; }

    public decimal? KpiTarget { get; set; }

    public DateOnly KpiDate { get; set; }

    public string? Source { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual SysRol Role { get; set; } = null!;
}
