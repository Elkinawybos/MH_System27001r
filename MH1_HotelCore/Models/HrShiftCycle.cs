using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrShiftCycle
{
    public int CycleId { get; set; }

    public int EmpId { get; set; }

    public string ShiftCode { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int? TotalDays { get; set; }

    public int? OffDays { get; set; }

    public bool IsApproved { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ShiftCloseTime { get; set; }

    public string? ShiftStatus { get; set; }

    public int? ShiftClosedBy { get; set; }

    public virtual HrEmp Emp { get; set; } = null!;

    public virtual ICollection<PosTransaction> PosTransactions { get; set; } = new List<PosTransaction>();

    public virtual HrShiftType ShiftCodeNavigation { get; set; } = null!;
}
