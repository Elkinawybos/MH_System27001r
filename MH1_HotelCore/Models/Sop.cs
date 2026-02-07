using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Sop
{
    public int Sopid { get; set; }

    public string Sopcode { get; set; } = null!;

    public string Soptitle { get; set; } = null!;

    public int? DeptId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? ApprovedByEmpId { get; set; }

    public string? Status { get; set; }

    public string? DocumentRef { get; set; }

    public string? Remarks { get; set; }

    public virtual ICollection<ActionPlan> ActionPlans { get; set; } = new List<ActionPlan>();

    public virtual Department? Dept { get; set; }
}
