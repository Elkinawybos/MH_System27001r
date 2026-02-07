using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class StoreTransaction
{
    public int TransactionId { get; set; }

    public int StoreId { get; set; }

    public int ItemId { get; set; }

    public int Quantity { get; set; }

    public string TransactionType { get; set; } = null!;

    public DateTime? TransactionDate { get; set; }

    public int? DeptId { get; set; }

    public int? RelatedOrderId { get; set; }

    public string? Notes { get; set; }

    public virtual StoreItem Item { get; set; } = null!;

    public virtual StoresMaster Store { get; set; } = null!;
}
