using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrEmp
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int DeptId { get; set; }

    public string? JobTitle { get; set; }

    public bool? IsResident { get; set; }

    public DateOnly? HireDate { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? Qualification { get; set; }

    public string? QualificationType { get; set; }

    public string? NationalId { get; set; }

    public string? Address { get; set; }

    public decimal? BaseSalary { get; set; }

    public string? ContractType { get; set; }

    public string? InsuranceStatus { get; set; }

    public string? InsuranceNumber { get; set; }

    public int? Age { get; set; }

    public string? AgeGroup { get; set; }

    public int? ServiceYears { get; set; }

    public string? ServiceGroup { get; set; }

    public string? MaritalStatus { get; set; }

    public string? Religion { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? EmergencyContact { get; set; }

    public decimal? LeaveAnnualEntitled { get; set; }

    public decimal? LeaveAnnualUsed { get; set; }

    public decimal? LeaveAnnualRemaining { get; set; }

    public decimal? LeaveCasualEntitled { get; set; }

    public decimal? LeaveCasualUsed { get; set; }

    public decimal? LeaveCasualRemaining { get; set; }

    public string? SanctionType { get; set; }

    public int? SanctionCount { get; set; }

    public string? FingerPrintCode { get; set; }

    public string? PhotoPath { get; set; }

    public string? OrderCode { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? AccommodationType { get; set; }

    public string? ShiftPattern { get; set; }

    public string? AccommodationStatus { get; set; }

    public int? PreviousInsuranceYears { get; set; }

    public int? PreviousInsuranceMonths { get; set; }

    public int? PreviousInsuranceDays { get; set; }

    public int? ServiceMonths { get; set; }

    public int? ServiceDays { get; set; }

    public string? ShiftCode { get; set; }

    public int? AccommodationPlaceId { get; set; }

    public virtual HrAccommodationPlace? AccommodationPlace { get; set; }

    public virtual ICollection<ActionPlan> ActionPlanApprovedByEmps { get; set; } = new List<ActionPlan>();

    public virtual ICollection<ActionPlan> ActionPlanDelegatedApprovers { get; set; } = new List<ActionPlan>();

    public virtual ICollection<ActionPlanExecution> ActionPlanExecutions { get; set; } = new List<ActionPlanExecution>();

    public virtual ICollection<DailyAssignment> DailyAssignments { get; set; } = new List<DailyAssignment>();

    public virtual ICollection<EquipmentFaultReport> EquipmentFaultReports { get; set; } = new List<EquipmentFaultReport>();

    public virtual ICollection<FinDeductionOrder> FinDeductionOrders { get; set; } = new List<FinDeductionOrder>();

    public virtual ICollection<GuestComplaint> GuestComplaints { get; set; } = new List<GuestComplaint>();

    public virtual ICollection<HousekeepingAssignment> HousekeepingAssignments { get; set; } = new List<HousekeepingAssignment>();

    public virtual ICollection<HrAccommodationLogsArchived> HrAccommodationLogsArchiveds { get; set; } = new List<HrAccommodationLogsArchived>();

    public virtual ICollection<HrAtt> HrAtts { get; set; } = new List<HrAtt>();

    public virtual ICollection<HrFingerprintBinding> HrFingerprintBindings { get; set; } = new List<HrFingerprintBinding>();

    public virtual ICollection<HrFingerprintUser> HrFingerprintUsers { get; set; } = new List<HrFingerprintUser>();

    public virtual ICollection<HrLeave> HrLeaves { get; set; } = new List<HrLeave>();

    public virtual ICollection<HrSan> HrSanEmps { get; set; } = new List<HrSan>();

    public virtual ICollection<HrSan> HrSanHrReviewEmps { get; set; } = new List<HrSan>();

    public virtual ICollection<HrShiftCycle> HrShiftCycles { get; set; } = new List<HrShiftCycle>();

    public virtual ICollection<InventoryAudit> InventoryAudits { get; set; } = new List<InventoryAudit>();

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual ICollection<PurchaseOrder> PurchaseOrderAccountantEmps { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<PurchaseOrder> PurchaseOrderStoreKeeperEmps { get; set; } = new List<PurchaseOrder>();

    public virtual HrShiftType? ShiftCodeNavigation { get; set; }
}
