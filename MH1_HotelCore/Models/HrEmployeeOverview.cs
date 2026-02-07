using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrEmployeeOverview
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int DeptId { get; set; }

    public string? JobTitle { get; set; }

    public string? AccommodationType { get; set; }

    public string? AccommodationStatus { get; set; }

    public string? ShiftPattern { get; set; }
}
