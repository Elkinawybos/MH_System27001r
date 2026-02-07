using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class GuestComplaint
{
    public int ComplaintId { get; set; }

    public string? GuestName { get; set; }

    public string? RoomNumber { get; set; }

    public DateTime? ComplaintDate { get; set; }

    public string ComplaintType { get; set; } = null!;

    public string ComplaintDescription { get; set; } = null!;

    public int? ReportedByEmpId { get; set; }

    public int? AssignedToDeptId { get; set; }

    public string? RootCauseAnalysis { get; set; }

    public int? ActionPlanId { get; set; }

    public string? ResolutionStatus { get; set; }

    public DateTime? ResolutionDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? HotelId { get; set; }

    public int? RoomId { get; set; }

    public virtual ActionPlan? ActionPlan { get; set; }

    public virtual Department? AssignedToDept { get; set; }

    public virtual ICollection<GuestFeedback> GuestFeedbacks { get; set; } = new List<GuestFeedback>();

    public virtual Hotel? Hotel { get; set; }

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual HrEmp? ReportedByEmp { get; set; }

    public virtual Room? Room { get; set; }
}
