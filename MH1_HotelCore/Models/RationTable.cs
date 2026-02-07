using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class RationTable
{
    public int RationId { get; set; }

    public string MealType { get; set; } = null!;

    public string ItemName { get; set; } = null!;

    public decimal GuestRation { get; set; }

    public decimal StaffRation { get; set; }

    public string Unit { get; set; } = null!;
}
