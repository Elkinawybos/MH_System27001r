using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrFingerprintUser
{
    public int FingerUserId { get; set; }

    public int EmpId { get; set; }

    public int FingerId { get; set; }

    public byte[]? TemplateData { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual HrEmp Emp { get; set; } = null!;
}
