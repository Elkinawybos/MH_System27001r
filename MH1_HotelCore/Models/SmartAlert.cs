using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SmartAlert
{
    public int AlertId { get; set; }

    public string AlertType { get; set; } = null!;

    public string? RelatedTable { get; set; }

    public int? RelatedRecordId { get; set; }

    public string Severity { get; set; } = null!;

    public string AlertMessage { get; set; } = null!;

    public bool? IsResolved { get; set; }

    public DateTime? CreatedAt { get; set; }
}
