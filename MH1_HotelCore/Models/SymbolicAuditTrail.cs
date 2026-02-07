using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SymbolicAuditTrail
{
    public int AuditId { get; set; }

    public string? TableName { get; set; }

    public int? RecordId { get; set; }

    public string? Action { get; set; }

    public int? PerformedBy { get; set; }

    public DateTime? ActionTime { get; set; }

    public string? Details { get; set; }

    public virtual WorkflowAction? PerformedByNavigation { get; set; }
}
