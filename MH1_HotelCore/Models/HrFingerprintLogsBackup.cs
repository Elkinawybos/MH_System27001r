using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrFingerprintLogsBackup
{
    public int LogId { get; set; }

    public string EmpNo { get; set; } = null!;

    public DateTime LogTime { get; set; }

    public string? Source { get; set; }

    public string? DeviceIp { get; set; }

    public DateTime? CreatedAt { get; set; }
}
