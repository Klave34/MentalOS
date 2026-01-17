using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class ai_chat_message
{
    public Guid id { get; set; }

    public Guid session_id { get; set; }

    /// <summary>
    /// enum: user, assistant, specialist
    /// </summary>
    public string sender { get; set; } = null!;

    public string content { get; set; } = null!;

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ai_chat_session session { get; set; } = null!;
}
