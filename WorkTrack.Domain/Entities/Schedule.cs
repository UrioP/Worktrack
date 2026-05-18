namespace WorkTrack.Domain.Entities;

public class Schedule
{
    public int ScheduleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public TimeSpan? LunchStart { get; set; }

    public TimeSpan? LunchEnd { get; set; }

    public int LateToleranceMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}