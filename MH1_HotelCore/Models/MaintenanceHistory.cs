using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class MaintenanceHistory
{
    public int MaintenanceId { get; set; }

    public int EquipmentId { get; set; }

    public DateOnly MaintenanceDate { get; set; }

    public string? ActionTaken { get; set; }

    public string? TechnicianName { get; set; }

    public DateOnly? NextReviewDate { get; set; }

    public virtual EquipmentMaster Equipment { get; set; } = null!;
}
