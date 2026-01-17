using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class ai_chat_session
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public string? title { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<ai_chat_message> ai_chat_messages { get; set; } = new List<ai_chat_message>();

    public virtual ICollection<ai_chat_summary> ai_chat_summaries { get; set; } = new List<ai_chat_summary>();

    public virtual user user { get; set; } = null!;
}
