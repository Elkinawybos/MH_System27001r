using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrWorkPolicy
{
    public int PolicyId { get; set; }

    public string? PolicyName { get; set; }

    public int? MinHoursPerDay { get; set; }

    public int? CycleDays { get; set; }

    public int? OffDays { get; set; }

    public bool? SplitHoursAllowed { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? TargetHours { get; set; }
}
