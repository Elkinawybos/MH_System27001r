using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HousekeepingAssignment
{
    public int AssignmentId { get; set; }

    public int DeptId { get; set; }

    public int AssignedToEmpId { get; set; }

    public string? RoomNumber { get; set; }

    public string TaskDescription { get; set; } = null!;

    public DateOnly? AssignmentDate { get; set; }

    public string? Status { get; set; }

    public DateTime? CompletionDate { get; set; }

    public int? ActionPlanId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ActionPlan? ActionPlan { get; set; }

    public virtual HrEmp AssignedToEmp { get; set; } = null!;

    public virtual Department Dept { get; set; } = null!;
}
