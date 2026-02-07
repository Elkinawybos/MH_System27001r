using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class PurchaseOrder
{
    public int OrderId { get; set; }

    public int HotelId { get; set; }

    public string OrderCode { get; set; } = null!;

    public DateOnly? OrderDate { get; set; }

    public int? ActionPlanId { get; set; }

    public int? AccountantEmpId { get; set; }

    public int? StoreKeeperEmpId { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Status { get; set; }

    public string? DocumentRefCode { get; set; }

    public int? SupplierId { get; set; }

    public virtual HrEmp? AccountantEmp { get; set; }

    public virtual ActionPlan? ActionPlan { get; set; }

    public virtual Hotel Hotel { get; set; } = null!;

    public virtual HrEmp? StoreKeeperEmp { get; set; }

    public virtual Supplier? Supplier { get; set; }
}
