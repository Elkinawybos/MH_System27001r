using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class TrainingRecord
{
    public int TrainingId { get; set; }

    public int DeptId { get; set; }

    public int? PointId { get; set; }

    public string TrainingCode { get; set; } = null!;

    public string? TrainingTitle { get; set; }

    public string? TrainerName { get; set; }

    public string? TrainingType { get; set; }

    public string? TargetGroup { get; set; }

    public DateOnly? TrainingDate { get; set; }

    public decimal? DurationHours { get; set; }

    public decimal? EvaluationScore { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }
}
