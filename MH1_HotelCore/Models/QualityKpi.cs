using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class QualityKpi
{
    public int QualityKpiid { get; set; }

    public string Kpiname { get; set; } = null!;

    public decimal? Kpivalue { get; set; }

    public decimal? TargetValue { get; set; }

    public string? SourceTable { get; set; }

    public int? SourceRecordId { get; set; }

    public int? DeptId { get; set; }

    public DateOnly? PeriodStart { get; set; }

    public DateOnly? PeriodEnd { get; set; }

    public DateTime? LastUpdated { get; set; }

    public string? Status { get; set; }

    public virtual Department? Dept { get; set; }
}
