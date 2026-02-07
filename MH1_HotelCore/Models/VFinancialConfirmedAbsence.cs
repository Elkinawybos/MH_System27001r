using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class VFinancialConfirmedAbsence
{
    public int EmpId { get; set; }

    public string FullName { get; set; } = null!;

    public DateOnly AttDate { get; set; }

    public string? AttType { get; set; }

    public string? OrderCode { get; set; }

    public string? OrderType { get; set; }

    public DateOnly? OrderDate { get; set; }

    public decimal? DeductionAbsence { get; set; }

    public string Status { get; set; } = null!;
}
