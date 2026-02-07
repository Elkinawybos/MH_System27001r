using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ComplaintWorkflowLog
{
    public int FlowId { get; set; }

    public int ComplaintId { get; set; }

    public int FromDeptId { get; set; }

    public int ToDeptId { get; set; }

    public string ActionTaken { get; set; } = null!;

    public int? DecisionOrderId { get; set; }

    public DateTime Timestamp { get; set; }
}
