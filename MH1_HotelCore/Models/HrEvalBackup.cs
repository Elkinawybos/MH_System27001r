using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrEvalBackup
{
    public int EvalId { get; set; }

    public int EmpId { get; set; }

    public int? DeptId { get; set; }

    public string? EvalPeriod { get; set; }

    public DateOnly EvalMonth { get; set; }

    public string? EvalType { get; set; }

    public decimal? Score { get; set; }

    public string? Result { get; set; }

    public string? EvaluatedBy { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }
}
