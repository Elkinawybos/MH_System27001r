using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrFingerprintBinding
{
    public int BindingId { get; set; }

    public int? EmpId { get; set; }

    public byte[]? FingerprintTemplate { get; set; }

    public string? DeviceId { get; set; }

    public DateTime? BoundAt { get; set; }

    public virtual HrEmp? Emp { get; set; }
}
