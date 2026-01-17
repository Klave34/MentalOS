using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class subscription_payment
{
    public Guid id { get; set; }

    public Guid subscription_id { get; set; }

    public Guid user_id { get; set; }

    public int amount_cents { get; set; }

    public string currency { get; set; } = null!;

    /// <summary>
    /// np. stripe/payu/mock
    /// </summary>
    public string provider { get; set; } = null!;

    public string? provider_payment_id { get; set; }

    /// <summary>
    /// enum: pending, paid, failed, refunded
    /// </summary>
    public string status { get; set; } = null!;

    public DateTime? paid_at { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual invoice? invoice { get; set; }

    public virtual subscription subscription { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
