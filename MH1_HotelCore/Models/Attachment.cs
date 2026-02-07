using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Attachment
{
    public int AttachmentId { get; set; }

    public string RelatedTable { get; set; } = null!;

    public int RelatedRecordId { get; set; }

    public string? FilePath { get; set; }

    public byte[]? FileBlob { get; set; }

    public string FileType { get; set; } = null!;

    public int UploadedByUserId { get; set; }

    public DateTime UploadedAt { get; set; }
}
