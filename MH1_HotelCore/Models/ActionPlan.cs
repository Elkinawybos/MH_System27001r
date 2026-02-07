using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ActionPlan
{
    public int PlanId { get; set; }

    public int? RelatedAuditId { get; set; }

    public int? RelatedRiskId { get; set; }

    public int DeptId { get; set; }

    public string PlanCode { get; set; } = null!;

    public string? PlanTitle { get; set; }

    public string? Responsible { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public decimal? CompletionPercent { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? DocumentRefCode { get; set; }

    public string? RelatedTable { get; set; }

    public int? RelatedRecordId { get; set; }

    public bool? IsApproved { get; set; }

    public int? ApprovedByEmpId { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? ApproverRoleType { get; set; }

    public int? DelegatedApproverId { get; set; }

    public string? PaperReferenceNumber { get; set; }

    public string? ArchiveDocumentNumber { get; set; }

    public string? ApprovalPath { get; set; }

    public string? UrgencyLevel { get; set; }

    public decimal? FinancialImpact { get; set; }

    public int? Sopid { get; set; }

    public virtual ICollection<ActionPlanExecution> ActionPlanExecutions { get; set; } = new List<ActionPlanExecution>();

    public virtual HrEmp? ApprovedByEmp { get; set; }

    public virtual ICollection<CapaLog> CapaLogs { get; set; } = new List<CapaLog>();

    public virtual HrEmp? DelegatedApprover { get; set; }

    public virtual ICollection<GuestComplaint> GuestComplaints { get; set; } = new List<GuestComplaint>();

    public virtual ICollection<HousekeepingAssignment> HousekeepingAssignments { get; set; } = new List<HousekeepingAssignment>();

    public virtual ICollection<InventoryAudit> InventoryAudits { get; set; } = new List<InventoryAudit>();

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual Sop? Sop { get; set; }
}
