using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrOrdBackup
{
    public int OrderId { get; set; }

    public string OrderCode { get; set; } = null!;

    public int EmpId { get; set; }

    public int? DeptId { get; set; }

    public string? OrderType { get; set; }

    public DateOnly OrderDate { get; set; }

    public string? IssuedBy { get; set; }

    public string? Description { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }
}
