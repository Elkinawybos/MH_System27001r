using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class TrainingModule
{
    public int TrainingId { get; set; }

    public string ModuleName { get; set; } = null!;

    public string? Description { get; set; }

    public int? DurationHours { get; set; }

    public string? TrainerName { get; set; }

    public int DeptId { get; set; }

    public DateTime CreatedAt { get; set; }
}
