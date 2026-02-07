using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SmartAlertRule
{
    public int RuleId { get; set; }

    public string RuleName { get; set; } = null!;

    public string ConditionSql { get; set; } = null!;

    public string Severity { get; set; } = null!;

    public string? NotificationUsers { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }
}
