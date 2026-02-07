using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class MaintenanceRequest
{
    public int RequestId { get; set; }

    public int? ComplaintId { get; set; }

    public int DeptId { get; set; }

    public DateTime? RequestDate { get; set; }

    public string RequestType { get; set; } = null!;

    public string RequestDescription { get; set; } = null!;

    public int? AssignedToEmpId { get; set; }

    public int? ActionPlanId { get; set; }

    public string? Status { get; set; }

    public DateTime? CompletionDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? HotelId { get; set; }

    public int? RoomId { get; set; }

    public virtual ActionPlan? ActionPlan { get; set; }

    public virtual HrEmp? AssignedToEmp { get; set; }

    public virtual GuestComplaint? Complaint { get; set; }

    public virtual Department Dept { get; set; } = null!;

    public virtual Hotel? Hotel { get; set; }

    public virtual Room? Room { get; set; }
}
