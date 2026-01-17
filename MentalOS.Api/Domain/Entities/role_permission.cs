using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class role_permission
{
    public Guid id { get; set; }

    public Guid role_id { get; set; }

    public Guid permission_id { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual permission permission { get; set; } = null!;

    public virtual role role { get; set; } = null!;
}
