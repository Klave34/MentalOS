using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class streak_history
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public DateOnly date { get; set; }

    /// <summary>
    /// enum: increment, reset, maintain
    /// </summary>
    public string action { get; set; } = null!;

    public int streak_value { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual user user { get; set; } = null!;
}
