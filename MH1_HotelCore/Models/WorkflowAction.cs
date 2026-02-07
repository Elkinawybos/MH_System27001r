using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class WorkflowAction
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string RoleCode { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AdminEffectivenessLog> AdminEffectivenessLogs { get; set; } = new List<AdminEffectivenessLog>();

    public virtual ICollection<ApplicationLog> ApplicationLogs { get; set; } = new List<ApplicationLog>();

    public virtual ICollection<HrExecutionPlan> HrExecutionPlans { get; set; } = new List<HrExecutionPlan>();

    public virtual ICollection<SymbolicAuditTrail> SymbolicAuditTrails { get; set; } = new List<SymbolicAuditTrail>();

    public virtual ICollection<SystemDesignNote> SystemDesignNotes { get; set; } = new List<SystemDesignNote>();

    public virtual ICollection<WorkflowReview> WorkflowReviews { get; set; } = new List<WorkflowReview>();
}
