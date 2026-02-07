using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class UserActivityLog
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public int? HotelId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? LastLogin { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual SysRol Role { get; set; } = null!;
}
