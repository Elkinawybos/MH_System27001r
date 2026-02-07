using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class StoresMaster
{
    public int StoreId { get; set; }

    public string StoreName { get; set; } = null!;

    public string StoreType { get; set; } = null!;

    public string? Location { get; set; }

    public int? DeptId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<StoreTransaction> StoreTransactions { get; set; } = new List<StoreTransaction>();
}
