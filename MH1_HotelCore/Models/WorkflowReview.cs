using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class WorkflowReview
{
    public int ReviewId { get; set; }

    public int? LogId { get; set; }

    public int? ReviewedBy { get; set; }

    public string? ReviewNotes { get; set; }

    public DateTime? ReviewDate { get; set; }

    public virtual ApplicationLog? Log { get; set; }

    public virtual WorkflowAction? ReviewedByNavigation { get; set; }
}
