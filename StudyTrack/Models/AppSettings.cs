namespace StudyTrack.Models;

/// <summary>
/// User preferences stored separately from the study database.
/// </summary>
public class AppSettings
{
    public bool RemindersEnabled { get; set; } = true;
    public int ReminderHoursBefore { get; set; } = 24;
    public string Theme { get; set; } = "Light";
}
