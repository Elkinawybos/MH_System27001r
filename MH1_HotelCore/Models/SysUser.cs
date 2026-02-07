using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SysUser
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public int? RoleId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? HotelId { get; set; }

    public virtual Hotel? Hotel { get; set; }
}
