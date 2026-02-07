using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class PosSalesView
{
    public int TransactionId { get; set; }

    public DateTime TransactionDate { get; set; }

    public string ProductName { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? PaymentMethod { get; set; }

    public string? Notes { get; set; }
}
