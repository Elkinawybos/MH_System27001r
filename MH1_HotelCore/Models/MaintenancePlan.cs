using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class MaintenancePlan
{
    public int PlanId { get; set; }

    public int EquipmentId { get; set; }

    public int MonthNumber { get; set; }

    public int YearValue { get; set; }

    public string? PlannedAction { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public virtual EquipmentMaster Equipment { get; set; } = null!;
}
