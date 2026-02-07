using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SysRolePermission
{
    public int RoleId { get; set; }

    public string PermissionCode { get; set; } = null!;

    public string PermissionName { get; set; } = null!;

    public bool IsGranted { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual SysRol Role { get; set; } = null!;
}
