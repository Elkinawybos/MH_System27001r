using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrSanBackup
{
    public int SanctionId { get; set; }

    public int EmpId { get; set; }

    public int? DeptId { get; set; }

    public string? SanctionType { get; set; }

    public string? Reason { get; set; }

    public DateOnly? SanctionDate { get; set; }

    public string? OrderCode { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }
}
