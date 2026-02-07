using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrAccommodationLogsArchived
{
    public int LogId { get; set; }

    public string EmpCode { get; set; } = null!;

    public DateOnly CheckDate { get; set; }

    public DateTime CheckTime { get; set; }

    public string CheckType { get; set; } = null!;

    public string? Source { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual HrEmp EmpCodeNavigation { get; set; } = null!;
}
