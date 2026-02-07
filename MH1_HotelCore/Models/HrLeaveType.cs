using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrLeaveType
{
    public int LeaveTypeId { get; set; }

    public string? LeaveTypeName { get; set; }

    public int? LeaveDays { get; set; }

    public bool? IsDeductedFromBalance { get; set; }

    public string? Description { get; set; }
}
