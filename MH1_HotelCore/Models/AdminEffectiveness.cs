using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class AdminEffectiveness
{
    public int DeptId { get; set; }

    public int? TotalActionPlans { get; set; }

    public int? ExecutedPlans { get; set; }

    public int? ClosedComplaints { get; set; }
}
