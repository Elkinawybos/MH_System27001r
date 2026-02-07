using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ScriptExecutionLog
{
    public int LogId { get; set; }

    public int StepOrder { get; set; }

    public string StepName { get; set; } = null!;

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public bool? Success { get; set; }

    public string? Message { get; set; }
}
