using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class subscription_plan
{
    public Guid id { get; set; }

    /// <summary>
    /// np. premium_monthly, premium_yearly
    /// </summary>
    public string code { get; set; } = null!;

    public string name { get; set; } = null!;

    public int price_cents { get; set; }

    public string currency { get; set; } = null!;

    /// <summary>
    /// enum: month, year
    /// </summary>
    public string interval { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<subscription> subscriptions { get; set; } = new List<subscription>();
}
