using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class SystemDesignNote
{
    public int NoteId { get; set; }

    public string? NoteTitle { get; set; }

    public string? NoteContent { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual WorkflowAction? CreatedByNavigation { get; set; }
}
