using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class FinDeductionOrder
{
    public int DeductionId { get; set; }

    public int SanctionId { get; set; }

    public decimal DeductionAmount { get; set; }

    public int? FinanceReviewerEmpId { get; set; }

    public string? DocumentRefCode { get; set; }

    public DateTime? FinanceApprovalDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual HrEmp? FinanceReviewerEmp { get; set; }

    public virtual HrSan Sanction { get; set; } = null!;
}
