using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class PosTransaction
{
    public int TransactionId { get; set; }

    public int ItemId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public DateTime TransactionDate { get; set; }

    public string? PaymentMethod { get; set; }

    public string? Notes { get; set; }

    public int? HotelId { get; set; }

    public int? JournalEntryId { get; set; }

    public int? ShiftId { get; set; }

    public virtual Hotel? Hotel { get; set; }

    public virtual HrShiftCycle? Shift { get; set; }
}
