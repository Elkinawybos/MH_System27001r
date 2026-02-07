using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SysFieldMap
{
    public int FieldId { get; set; }

    public string? TableName { get; set; }

    public string? FieldName { get; set; }

    public string? DisplayName { get; set; }

    public string? FieldType { get; set; }

    public string? UsageContext { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }
}
