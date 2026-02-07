using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class DailySalesSummary
{
    public DateOnly? SaleDate { get; set; }

    public string ProductName { get; set; } = null!;

    public int? TotalUnitsSold { get; set; }

    public decimal? TotalRevenue { get; set; }

    public int? TransactionsCount { get; set; }

    public string? PaymentMethod { get; set; }
}
