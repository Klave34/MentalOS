using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class personality_profile
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    /// <summary>
    /// enum np.: supportive, balanced, direct
    /// </summary>
    public string personality_type { get; set; } = null!;

    public string? traits { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual user user { get; set; } = null!;
}
