using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class DailyAssignment
{
    public int AssignmentId { get; set; }

    public int HotelId { get; set; }

    public DateOnly AssignmentDate { get; set; }

    public int DeptId { get; set; }

    public int? AssignedToEmpId { get; set; }

    public string TaskType { get; set; } = null!;

    public string? CompletionStatus { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual HrEmp? AssignedToEmp { get; set; }

    public virtual Department Dept { get; set; } = null!;

    public virtual Hotel Hotel { get; set; } = null!;
}
