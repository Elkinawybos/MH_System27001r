using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HotelService
{
    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string ServiceType { get; set; } = null!;

    public decimal UnitCost { get; set; }
}
