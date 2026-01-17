using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class ai_chat_summary
{
    public Guid id { get; set; }

    public Guid session_id { get; set; }

    public string summary { get; set; } = null!;

    /// <summary>
    /// np. gpt-4.1 / inny
    /// </summary>
    public string? model { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ai_chat_session session { get; set; } = null!;
}
