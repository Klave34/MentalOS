using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class task_notification
{
    public Guid id { get; set; }

    public Guid task_id { get; set; }

    public DateTime notify_at { get; set; }

    public bool is_sent { get; set; }

    public DateTime? sent_at { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual task1 task { get; set; } = null!;
}
