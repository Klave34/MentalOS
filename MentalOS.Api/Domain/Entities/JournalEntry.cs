using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class JournalEntry
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public string Content { get; set; } = null!;

    public string? MoodTag { get; set; }

    public bool IsDailySummary { get; set; }
}
