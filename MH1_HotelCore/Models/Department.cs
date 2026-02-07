using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Department
{
    public int DeptId { get; set; }

    public string DeptCode { get; set; } = null!;

    public string DeptName { get; set; } = null!;

    public string? DeptType { get; set; }

    public int? HotelId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? ParentDeptId { get; set; }

    public virtual ICollection<DailyAssignment> DailyAssignments { get; set; } = new List<DailyAssignment>();

    public virtual ICollection<EquipmentFaultReport> EquipmentFaultReports { get; set; } = new List<EquipmentFaultReport>();

    public virtual ICollection<EquipmentMaster> EquipmentMasters { get; set; } = new List<EquipmentMaster>();

    public virtual ICollection<GuestComplaint> GuestComplaints { get; set; } = new List<GuestComplaint>();

    public virtual ICollection<HousekeepingAssignment> HousekeepingAssignments { get; set; } = new List<HousekeepingAssignment>();

    public virtual ICollection<Department> InverseParentDept { get; set; } = new List<Department>();

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual ICollection<ManagementReview> ManagementReviews { get; set; } = new List<ManagementReview>();

    public virtual ICollection<OperationKpi> OperationKpis { get; set; } = new List<OperationKpi>();

    public virtual Department? ParentDept { get; set; }

    public virtual ICollection<QualityKpi> QualityKpis { get; set; } = new List<QualityKpi>();

    public virtual ICollection<Sop> Sops { get; set; } = new List<Sop>();
}
