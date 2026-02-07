using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class DataSyncQueue
{
    public int SyncId { get; set; }

    public int HotelId { get; set; }

    public string TableName { get; set; } = null!;

    public int RecordId { get; set; }

    public string Operation { get; set; } = null!;

    public string? SyncStatus { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? SyncedAt { get; set; }
}
