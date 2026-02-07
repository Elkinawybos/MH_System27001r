using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class CustomReportLayout
{
    public int LayoutId { get; set; }

    public string? ReportName { get; set; }

    public string? HeaderText { get; set; }

    public string? DescriptionTop { get; set; }

    public string? DescriptionBottom { get; set; }

    public int? SignatureCount { get; set; }

    public string? SignatureStyle { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsDefault { get; set; }
}
