using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class user_item
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public Guid item_id { get; set; }

    public DateTime purchased_at { get; set; }

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual shop_item item { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
