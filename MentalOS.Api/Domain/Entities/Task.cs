using System;
using System.Collections.Generic;

namespace MentalOS.Api.Domain.Entities;

public partial class Task
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public TimeSpan? Time { get; set; }

    public string Category { get; set; } = null!;

    public bool HighPriority { get; set; }

    public bool IsCompleted { get; set; }
}
