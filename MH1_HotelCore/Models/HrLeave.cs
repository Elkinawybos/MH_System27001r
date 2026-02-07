using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrLeave
{
    public int LeaveId { get; set; }

    public int EmpId { get; set; }

    public int? DeptId { get; set; }

    public string? LeaveType { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? TotalDays { get; set; }

    public string? OrderCode { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual HrEmp Emp { get; set; } = null!;
}
