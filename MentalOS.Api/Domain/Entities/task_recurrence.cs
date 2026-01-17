using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class task_recurrence
{
    public Guid id { get; set; }

    public Guid task_id { get; set; }

    /// <summary>
    /// np. FREQ=WEEKLY;INTERVAL=1;BYDAY=MO,WE,FR
    /// </summary>
    public string rrule { get; set; } = null!;

    /// <summary>
    /// np. Europe/Warsaw
    /// </summary>
    public string timezone { get; set; } = null!;

    public DateOnly? recurrence_end_date { get; set; }

    public int? recurrence_count { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual task1 task { get; set; } = null!;
}
