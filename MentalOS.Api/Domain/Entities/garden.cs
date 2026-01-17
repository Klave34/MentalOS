using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class garden
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    /// <summary>
    /// np. &apos;Mój ogród&apos;
    /// </summary>
    public string name { get; set; } = null!;

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<garden_plot> garden_plots { get; set; } = new List<garden_plot>();

    public virtual user user { get; set; } = null!;
}
