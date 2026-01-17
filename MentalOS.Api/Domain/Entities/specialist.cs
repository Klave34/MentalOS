using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class specialist
{
    public Guid id { get; set; }

    /// <summary>
    /// specjalista to też konto user z rolą specialist
    /// </summary>
    public Guid user_id { get; set; }

    public string? license_number { get; set; }

    /// <summary>
    /// psycholog/psychiatra/inne
    /// </summary>
    public string? specialization { get; set; }

    public string? bio { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual user user { get; set; } = null!;

    public virtual ICollection<user_specialist_access> user_specialist_accesses { get; set; } = new List<user_specialist_access>();
}
