using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ActionPlanExecution
{
    public int ExecutionId { get; set; }

    public int PlanId { get; set; }

    public string? ExecutionStatus { get; set; }

    public int? ExecutedByEmpId { get; set; }

    public DateTime? ExecutionDate { get; set; }

    public string? ExecutionNotes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual HrEmp? ExecutedByEmp { get; set; }

    public virtual ActionPlan Plan { get; set; } = null!;
}
