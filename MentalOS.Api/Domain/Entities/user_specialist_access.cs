using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class user_specialist_access
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public Guid specialist_id { get; set; }

    /// <summary>
    /// enum: summaries, journal, stats, full
    /// </summary>
    public string access_level { get; set; } = null!;

    public DateTime granted_at { get; set; }

    public DateTime? revoked_at { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual specialist specialist { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
