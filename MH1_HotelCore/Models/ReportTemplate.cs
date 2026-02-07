using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class ReportTemplate
{
    public int TemplateId { get; set; }

    public string TemplateName { get; set; } = null!;

    public string ReportType { get; set; } = null!;

    public string? FilePath { get; set; }

    public byte[]? FileBlob { get; set; }

    public string FileExtension { get; set; } = null!;

    public int UploadedByUserId { get; set; }

    public DateTime UploadedAt { get; set; }

    public bool IsActive { get; set; }
}
