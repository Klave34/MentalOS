using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class shop_item
{
    public Guid id { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public int price { get; set; }

    /// <summary>
    /// enum: theme, avatar, feature, practice, premium_credit
    /// </summary>
    public string type { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<user_item> user_items { get; set; } = new List<user_item>();
}
