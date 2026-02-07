using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class UnifiedMealAnalysis
{
    public DateOnly MealDate { get; set; }

    public string MealType { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public int GuestCount { get; set; }

    public int StaffCount { get; set; }

    public decimal PlannedGuestQty { get; set; }

    public decimal PlannedStaffQty { get; set; }

    public decimal? TotalPlannedQty { get; set; }

    public decimal ActualConsumedQty { get; set; }

    public decimal? DifferenceQty { get; set; }
}
