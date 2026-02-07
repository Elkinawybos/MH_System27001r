using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SysRol
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public bool? CanAccessHr { get; set; }

    public bool? CanAccessFinance { get; set; }

    public bool? CanModifySettings { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<AdminEffectivenessLog> AdminEffectivenessLogs { get; set; } = new List<AdminEffectivenessLog>();

    public virtual ICollection<FinUserAccount> FinUserAccounts { get; set; } = new List<FinUserAccount>();

    public virtual ICollection<TimeSeriesKpiLog> TimeSeriesKpiLogs { get; set; } = new List<TimeSeriesKpiLog>();

    public virtual ICollection<UserActivityLog> UserActivityLogs { get; set; } = new List<UserActivityLog>();
}
