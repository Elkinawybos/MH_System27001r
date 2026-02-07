using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class GuestsMeal
{
    public int GuestId { get; set; }

    public string FullName { get; set; } = null!;

    public DateOnly MealDate { get; set; }

    public bool Breakfast { get; set; }

    public bool Lunch { get; set; }

    public bool Dinner { get; set; }
}
