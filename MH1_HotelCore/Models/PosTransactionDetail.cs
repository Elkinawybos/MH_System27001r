using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class PosTransactionDetail
{
    public int DetailId { get; set; }

    public int TransactionId { get; set; }

    public string SourceType { get; set; } = null!;

    public int SourceItemId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPriceSnapshot { get; set; }

    public decimal LineTotal { get; set; }
}
