using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ManagementReview
{
    public int ReviewId { get; set; }

    public DateTime? ReviewDate { get; set; }

    public int? DeptId { get; set; }

    public string? ConductedBy { get; set; }

    public string? TopicsDiscussed { get; set; }

    public string? Decisions { get; set; }

    public string? Recommendations { get; set; }

    public string? FollowUpActions { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Department? Dept { get; set; }
}
