using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrFingerprintSetting
{
    public int SettingId { get; set; }

    public string DeviceIp { get; set; } = null!;

    public int DevicePort { get; set; }

    public string? DeviceName { get; set; }

    public int? HotelId { get; set; }

    public DateTime LastUpdated { get; set; }
}
