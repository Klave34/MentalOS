using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class user
{
    public Guid id { get; set; }

    public string email { get; set; } = null!;

    public string password_hash { get; set; } = null!;

    public string? first_name { get; set; }

    public string? last_name { get; set; }

    public string? avatar { get; set; }

    public int streak_count { get; set; }

    public bool streak_active { get; set; }

    public int coins_balance { get; set; }

    public bool is_premium { get; set; }

    public DateTime created_at { get; set; }

    public Guid? created_by { get; set; }

    public DateTime updated_at { get; set; }

    public Guid? updated_by { get; set; }

    public DateTime? deleted_at { get; set; }

    public Guid? deleted_by { get; set; }

    public virtual ICollection<ai_chat_session> ai_chat_sessions { get; set; } = new List<ai_chat_session>();

    public virtual ICollection<coin_transaction> coin_transactions { get; set; } = new List<coin_transaction>();

    public virtual ICollection<daily_summary> daily_summaries { get; set; } = new List<daily_summary>();

    public virtual ICollection<daily_test> daily_tests { get; set; } = new List<daily_test>();

    public virtual ICollection<garden> gardens { get; set; } = new List<garden>();

    public virtual ICollection<invoice> invoices { get; set; } = new List<invoice>();

    public virtual ICollection<journal_entry> journal_entries { get; set; } = new List<journal_entry>();

    public virtual personality_profile? personality_profile { get; set; }

    public virtual specialist? specialist { get; set; }

    public virtual ICollection<streak_history> streak_histories { get; set; } = new List<streak_history>();

    public virtual ICollection<subscription_payment> subscription_payments { get; set; } = new List<subscription_payment>();

    public virtual ICollection<subscription> subscriptions { get; set; } = new List<subscription>();

    public virtual ICollection<task1> task1s { get; set; } = new List<task1>();

    public virtual ICollection<user_item> user_items { get; set; } = new List<user_item>();

    public virtual ICollection<user_role> user_roles { get; set; } = new List<user_role>();

    public virtual ICollection<user_specialist_access> user_specialist_accesses { get; set; } = new List<user_specialist_access>();
}
