using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class role
{
    public Guid id { get; set; }

    /// <summary>
    /// np. user, admin, specialist
    /// </summary>
    public string name { get; set; } = null!;

    public string? description { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<role_permission> role_permissions { get; set; } = new List<role_permission>();

    public virtual ICollection<user_role> user_roles { get; set; } = new List<user_role>();
}
