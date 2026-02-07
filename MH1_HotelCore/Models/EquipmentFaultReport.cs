using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class EquipmentFaultReport
{
    public int FaultId { get; set; }

    public int EquipmentId { get; set; }

    public DateOnly FaultDate { get; set; }

    public string? FaultDescription { get; set; }

    public int DeptId { get; set; }

    public int ReporterEmpId { get; set; }

    public string? ActionTaken { get; set; }

    public DateTime ReportTime { get; set; }

    public string? TechnicianName { get; set; }

    public virtual Department Dept { get; set; } = null!;

    public virtual EquipmentMaster Equipment { get; set; } = null!;

    public virtual HrEmp ReporterEmp { get; set; } = null!;
}
