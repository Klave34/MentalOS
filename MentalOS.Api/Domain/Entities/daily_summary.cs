using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class daily_summary
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public DateOnly summary_date { get; set; }

    public Guid journal_entry_id { get; set; }

    public string ai_summary { get; set; } = null!;

    public string? dominant_emotions { get; set; }

    public string? recommendations { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual journal_entry journal_entry { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
