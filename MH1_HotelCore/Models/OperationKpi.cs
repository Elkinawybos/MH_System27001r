using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class OperationKpi
{
    public int Kpiid { get; set; }

    public string Kpiname { get; set; } = null!;

    public decimal? Kpivalue { get; set; }

    public decimal? TargetValue { get; set; }

    public int? DeptId { get; set; }

    public string? RelatedTable { get; set; }

    public int? RelatedRecordId { get; set; }

    public DateOnly? PeriodStart { get; set; }

    public DateOnly? PeriodEnd { get; set; }

    public DateTime? LastUpdated { get; set; }

    public string? Status { get; set; }

    public virtual Department? Dept { get; set; }
}
