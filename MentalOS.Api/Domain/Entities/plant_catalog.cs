using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class plant_catalog
{
    public Guid id { get; set; }

    public string name { get; set; } = null!;

    /// <summary>
    /// enum: common, rare, epic
    /// </summary>
    public string rarity { get; set; } = null!;

    public int grow_time_minutes { get; set; }

    /// <summary>
    /// koszt sadzonki, jeśli kupowana za coins
    /// </summary>
    public int coin_cost { get; set; }

    public string? asset_url { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<planting> plantings { get; set; } = new List<planting>();
}
