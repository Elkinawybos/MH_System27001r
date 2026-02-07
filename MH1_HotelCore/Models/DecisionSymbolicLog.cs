using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class DecisionSymbolicLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? ActionType { get; set; }

    public string? ActionDetails { get; set; }

    public DateOnly? DecisionDate { get; set; }

    public string? DecisionDay { get; set; }

    public string? DecisionMonth { get; set; }

    public string? DecisionYear { get; set; }
}
