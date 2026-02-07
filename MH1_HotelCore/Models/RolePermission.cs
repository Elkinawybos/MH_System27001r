using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class RolePermission
{
    public int RoleId { get; set; }

    public string PermissionCode { get; set; } = null!;

    public bool IsGranted { get; set; }

    public DateTime CreatedAt { get; set; }
}
