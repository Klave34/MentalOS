using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class task1
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public string title { get; set; } = null!;

    public string? description { get; set; }

    public DateTime task_at { get; set; }

    /// <summary>
    /// enum: low, medium, high
    /// </summary>
    public string priority { get; set; } = null!;

    public string category { get; set; } = null!;

    public string? icon { get; set; }

    public bool is_completed { get; set; }

    public DateTime? completed_at { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<task_notification> task_notifications { get; set; } = new List<task_notification>();

    public virtual task_recurrence? task_recurrence { get; set; }

    public virtual user user { get; set; } = null!;
}
