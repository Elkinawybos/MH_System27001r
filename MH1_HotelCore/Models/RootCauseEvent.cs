using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class RootCauseEvent
{
    public int RootEventId { get; set; }

    public DateTime EventDate { get; set; }

    public int AdminUserId { get; set; }

    public string ActionType { get; set; } = null!;

    public string ActionDetails { get; set; } = null!;

    public string? ReasonCode { get; set; }

    public int HotelId { get; set; }

    public bool IsVisibleToOthers { get; set; }
}
