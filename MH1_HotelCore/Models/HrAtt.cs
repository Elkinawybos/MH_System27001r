using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrAtt
{
    public int AttId { get; set; }

    public int EmpId { get; set; }

    public int DeptId { get; set; }

    public DateOnly AttDate { get; set; }

    public TimeOnly AttTime { get; set; }

    public string? AttType { get; set; }

    public string? EntryMethod { get; set; }

    public string? ShiftCode { get; set; }

    public string? OrderCode { get; set; }

    public bool? IsLate { get; set; }

    public bool? IsAbsent { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? HotelId { get; set; }

    public virtual HrEmp Emp { get; set; } = null!;

    public virtual Hotel? Hotel { get; set; }
}
