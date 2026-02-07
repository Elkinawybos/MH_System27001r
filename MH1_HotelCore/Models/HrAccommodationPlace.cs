using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrAccommodationPlace
{
    public int PlaceId { get; set; }

    public string PlaceCode { get; set; } = null!;

    public string PlaceName { get; set; } = null!;

    public string? Location { get; set; }

    public int? Capacity { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<HrEmp> HrEmps { get; set; } = new List<HrEmp>();
}
