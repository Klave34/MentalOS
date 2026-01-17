using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class user_role
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public Guid role_id { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual role role { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
