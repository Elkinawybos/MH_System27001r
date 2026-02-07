using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class DepartmentsBackupDeptType
{
    public int DeptId { get; set; }

    public string DeptName { get; set; } = null!;

    public string? DeptType { get; set; }

    public int? ParentDeptId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
