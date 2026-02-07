using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class AdminEffectivenessLog
{
    public int EffectivenessId { get; set; }

    public int RoleId { get; set; }

    public int UserId { get; set; }

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public int? TasksAssigned { get; set; }

    public int? TasksCompleted { get; set; }

    public int? AlertsHandled { get; set; }

    public int? AuditFindings { get; set; }

    public decimal? DecisionScore { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual SysRol Role { get; set; } = null!;

    public virtual WorkflowAction User { get; set; } = null!;
}
