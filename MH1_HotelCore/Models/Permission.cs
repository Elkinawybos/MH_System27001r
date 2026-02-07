using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Permission
{
    public int PermissionId { get; set; }

    public string PermissionCode { get; set; } = null!;

    public string? Name { get; set; }

    public string? Category { get; set; }

    public DateTime CreatedAt { get; set; }
}
