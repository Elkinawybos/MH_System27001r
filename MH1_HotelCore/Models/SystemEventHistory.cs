using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SystemEventHistory
{
    public int EventId { get; set; }

    public DateTime EventDate { get; set; }

    public int UserId { get; set; }

    public int? DeptId { get; set; }

    public string EventType { get; set; } = null!;

    public string EventDetails { get; set; } = null!;

    public int HotelId { get; set; }

    public string? VisibleToRoles { get; set; }
}
