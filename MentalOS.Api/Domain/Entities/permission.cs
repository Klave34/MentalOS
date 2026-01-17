using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class permission
{
    public Guid id { get; set; }

    /// <summary>
    /// np. journal.read, journal.share, admin.manage_users
    /// </summary>
    public string code { get; set; } = null!;

    public string? description { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<role_permission> role_permissions { get; set; } = new List<role_permission>();
}
