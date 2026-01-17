using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class invoice
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public Guid payment_id { get; set; }

    public string invoice_number { get; set; } = null!;

    public DateTime issued_at { get; set; }

    public string seller { get; set; } = null!;

    public string buyer { get; set; } = null!;

    public string lines { get; set; } = null!;

    public int total_cents { get; set; }

    public string currency { get; set; } = null!;

    public string? pdf_url { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual subscription_payment payment { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
