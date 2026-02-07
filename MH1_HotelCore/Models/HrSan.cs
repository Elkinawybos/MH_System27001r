using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class HrSan
{
    public int SanctionId { get; set; }

    public int EmpId { get; set; }

    public int? DeptId { get; set; }

    public string? SanctionType { get; set; }

    public string? Reason { get; set; }

    public DateOnly? SanctionDate { get; set; }

    public string? OrderCode { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? HotelId { get; set; }

    public int? HrReviewEmpId { get; set; }

    public string? HrReviewNotes { get; set; }

    public bool? IsConfirmedByGm { get; set; }

    public virtual HrEmp Emp { get; set; } = null!;

    public virtual ICollection<FinDeductionOrder> FinDeductionOrders { get; set; } = new List<FinDeductionOrder>();

    public virtual Hotel? Hotel { get; set; }

    public virtual HrEmp? HrReviewEmp { get; set; }
}
