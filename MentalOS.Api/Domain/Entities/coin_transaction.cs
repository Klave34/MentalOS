using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class coin_transaction
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public int amount { get; set; }

    public string reason { get; set; } = null!;

    /// <summary>
    /// enum: earn, spend
    /// </summary>
    public string transaction_type { get; set; } = null!;

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual user user { get; set; } = null!;
}
