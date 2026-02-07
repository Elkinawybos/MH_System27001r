using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class EquipmentQualityReview
{
    public int ReviewId { get; set; }

    public int EquipmentId { get; set; }

    public DateOnly ReviewDate { get; set; }

    public string? Status { get; set; }

    public string? ReviewerName { get; set; }

    public string? Notes { get; set; }

    public virtual EquipmentMaster Equipment { get; set; } = null!;
}
