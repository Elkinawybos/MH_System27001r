using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class EquipmentMaster
{
    public int EquipmentId { get; set; }

    public string EquipmentName { get; set; } = null!;

    public string? Instruction { get; set; }

    public int DeptId { get; set; }

    public string? Notes { get; set; }

    public virtual Department Dept { get; set; } = null!;

    public virtual ICollection<EquipmentFaultReport> EquipmentFaultReports { get; set; } = new List<EquipmentFaultReport>();

    public virtual ICollection<EquipmentQualityReview> EquipmentQualityReviews { get; set; } = new List<EquipmentQualityReview>();

    public virtual ICollection<MaintenanceHistory> MaintenanceHistories { get; set; } = new List<MaintenanceHistory>();

    public virtual ICollection<MaintenancePlan> MaintenancePlans { get; set; } = new List<MaintenancePlan>();
}
