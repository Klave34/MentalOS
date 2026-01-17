using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class journal_entry
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public DateOnly entry_date { get; set; }

    /// <summary>
    /// enum np.: text, voice, ai_note, summary
    /// </summary>
    public string entry_type { get; set; } = null!;

    public string content { get; set; } = null!;

    public string? emotions { get; set; }

    public string? audio_url { get; set; }

    public int? audio_duration_seconds { get; set; }

    public string? transcription_text { get; set; }

    /// <summary>
    /// enum np.: pending, done, failed
    /// </summary>
    public string? transcription_status { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual daily_summary? daily_summary { get; set; }

    public virtual user user { get; set; } = null!;
}
