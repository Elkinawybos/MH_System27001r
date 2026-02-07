using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class InventoryAudit
{
    public int AuditId { get; set; }

    public int? ActionPlanId { get; set; }

    public string AuditType { get; set; } = null!;

    public DateOnly AuditDate { get; set; }

    public int AuditorEmpId { get; set; }

    public string AuditResult { get; set; } = null!;

    public decimal? VarianceAmount { get; set; }

    public string? AuditNotes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ActionPlan? ActionPlan { get; set; }

    public virtual HrEmp AuditorEmp { get; set; } = null!;
}
