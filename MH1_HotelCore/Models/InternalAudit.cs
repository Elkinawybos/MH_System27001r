using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class InternalAudit
{
    public int AuditId { get; set; }

    public int DeptId { get; set; }

    public int? PointId { get; set; }

    public string AuditCode { get; set; } = null!;

    public string? AuditType { get; set; }

    public string? AuditorName { get; set; }

    public DateOnly? AuditDate { get; set; }

    public string? Findings { get; set; }

    public decimal? Score { get; set; }

    public string? Recommendations { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<CapaLog> CapaLogs { get; set; } = new List<CapaLog>();
}
