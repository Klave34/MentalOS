using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class garden_plot
{
    public Guid id { get; set; }

    public Guid garden_id { get; set; }

    /// <summary>
    /// numer miejsca w ogrodzie
    /// </summary>
    public int plot_index { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual garden garden { get; set; } = null!;

    public virtual ICollection<planting> plantings { get; set; } = new List<planting>();
}
