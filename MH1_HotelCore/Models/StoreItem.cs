using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class StoreItem
{
    public int ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public int? MinStock { get; set; }

    public int? MaxStock { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<StoreTransaction> StoreTransactions { get; set; } = new List<StoreTransaction>();
}
