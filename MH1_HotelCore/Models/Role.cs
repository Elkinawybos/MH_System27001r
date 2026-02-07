using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public bool CanAccessFinance { get; set; }

    public bool CanAccessHr { get; set; }

    public bool CanModifySettings { get; set; }

    public int? RoleLevel { get; set; }

    public int? Description { get; set; }
}
