using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrPayrollBackup
{
    public int PayrollId { get; set; }

    public int EmpId { get; set; }

    public int? DeptId { get; set; }

    public DateOnly PayrollMonth { get; set; }

    public decimal BaseSalary { get; set; }

    public decimal? DeductionSanction { get; set; }

    public decimal? DeductionAbsence { get; set; }

    public decimal? NetSalary { get; set; }

    public DateOnly? ClosureDate { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }
}
