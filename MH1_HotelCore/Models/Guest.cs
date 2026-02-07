using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Guest
{
    public int GuestId { get; set; }

    public string FullName { get; set; } = null!;

    public string? NationalId { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<GuestFeedback> GuestFeedbacks { get; set; } = new List<GuestFeedback>();
}
