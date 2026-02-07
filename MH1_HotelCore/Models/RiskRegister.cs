using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class RiskRegister
{
    public int RiskId { get; set; }

    public int DeptId { get; set; }

    public string RiskCode { get; set; } = null!;

    public string? RiskTitle { get; set; }

    public string? RiskType { get; set; }

    public string? Source { get; set; }

    public string? Likelihood { get; set; }

    public string? Impact { get; set; }

    public string? MitigationPlan { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }
}
