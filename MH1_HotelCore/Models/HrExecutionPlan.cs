using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrExecutionPlan
{
    public int StepId { get; set; }

    public string? StepTitle { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateOnly? PlannedDate { get; set; }

    public DateOnly? CompletedDate { get; set; }

    public int? ResponsibleUserId { get; set; }

    public virtual WorkflowAction? ResponsibleUser { get; set; }
}
