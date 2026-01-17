using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class planting
{
    public Guid id { get; set; }

    public Guid plot_id { get; set; }

    public Guid plant_id { get; set; }

    public DateTime planted_at { get; set; }

    public DateTime ready_at { get; set; }

    public DateTime? harvested_at { get; set; }

    /// <summary>
    /// enum: growing, ready, harvested
    /// </summary>
    public string status { get; set; } = null!;

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual plant_catalog plant { get; set; } = null!;

    public virtual garden_plot plot { get; set; } = null!;
}
