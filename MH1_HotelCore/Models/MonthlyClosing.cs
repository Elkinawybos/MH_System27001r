using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class MonthlyClosing
{
    public int ClosingId { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public int TotalGuests { get; set; }

    public int TotalStaff { get; set; }

    public decimal TotalPlanned { get; set; }

    public decimal TotalConsumed { get; set; }

    public decimal Difference { get; set; }

    public DateTime ClosedAt { get; set; }
}
