using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrShiftType
{
    public string ShiftCode { get; set; } = null!;

    public string ShiftName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<HrEmp> HrEmps { get; set; } = new List<HrEmp>();

    public virtual ICollection<HrShiftCycle> HrShiftCycles { get; set; } = new List<HrShiftCycle>();
}
