using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class StaffAttendance
{
    public DateOnly AttDate { get; set; }

    public int StaffCount { get; set; }
}
