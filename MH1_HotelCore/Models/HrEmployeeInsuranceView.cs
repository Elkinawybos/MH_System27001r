using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrEmployeeInsuranceView
{
    public int EmpId { get; set; }

    public string EmpCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int DeptId { get; set; }

    public string? JobTitle { get; set; }

    public string InsuranceNumber { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public int? ServiceYears { get; set; }

    public int? PreviousInsuranceYears { get; set; }

    public int? CalculatedServiceYears { get; set; }

    public int? TotalInsuranceYears { get; set; }

    public int CalculatedEntitledDays { get; set; }

    public int CasualLeaveDays { get; set; }

    public int RegularLeaveDays { get; set; }

    public int EmergencyLeaveDays { get; set; }

    public int GrantLeaveDays { get; set; }

    public int OfficialMissionLeaveDays { get; set; }
}
