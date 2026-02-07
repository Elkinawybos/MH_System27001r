using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string? FullName { get; set; }

    public string PasswordHash { get; set; } = null!;

    public int? RoleId { get; set; }

    public int? HotelId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }
}
