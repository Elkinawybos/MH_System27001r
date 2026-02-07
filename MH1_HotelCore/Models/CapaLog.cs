using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class CapaLog
{
    public int Capaid { get; set; }

    public int? RelatedAuditId { get; set; }

    public int? RelatedActionPlanId { get; set; }

    public string? RootCause { get; set; }

    public string? ActionTaken { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public string? Remarks { get; set; }

    public virtual ActionPlan? RelatedActionPlan { get; set; }

    public virtual InternalAudit? RelatedAudit { get; set; }
}
