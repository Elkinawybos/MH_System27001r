using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class GuestFeedback
{
    public int FeedbackId { get; set; }

    public int? ComplaintId { get; set; }

    public int? GuestId { get; set; }

    public int? SatisfactionScore { get; set; }

    public string? FollowUpNotes { get; set; }

    public string? EscalationLevel { get; set; }

    public int? SlaTargetHours { get; set; }

    public int? SlaActualHours { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual GuestComplaint? Complaint { get; set; }

    public virtual Guest? Guest { get; set; }
}
