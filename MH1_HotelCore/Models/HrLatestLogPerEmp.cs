using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrLatestLogPerEmp
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int DeptId { get; set; }

    public string? JobTitle { get; set; }

    public DateTime? LogTime { get; set; }

    public string? DeviceIp { get; set; }

    public string? Source { get; set; }
}
