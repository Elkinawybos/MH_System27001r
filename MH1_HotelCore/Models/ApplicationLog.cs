using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ApplicationLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? Details { get; set; }

    public int? HotelId { get; set; }

    public virtual WorkflowAction? User { get; set; }

    public virtual ICollection<WorkflowReview> WorkflowReviews { get; set; } = new List<WorkflowReview>();
}
