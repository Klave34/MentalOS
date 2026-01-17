using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class subscription
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public Guid plan_id { get; set; }

    /// <summary>
    /// enum: active, canceled, past_due, trial
    /// </summary>
    public string status { get; set; } = null!;

    public DateTime start_at { get; set; }

    public DateTime current_period_start { get; set; }

    public DateTime current_period_end { get; set; }

    public DateTime? cancel_at { get; set; }

    public DateTime? canceled_at { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual subscription_plan plan { get; set; } = null!;

    public virtual ICollection<subscription_payment> subscription_payments { get; set; } = new List<subscription_payment>();

    public virtual user user { get; set; } = null!;
}
