using System.Globalization;
using StudyTrack.Models;

namespace StudyTrack.Helpers;

/// <summary>
/// Turns assignment details into the short texts and badge colours shown on the
/// Assignments and Calendar pages. Pure functions, so they are easy to unit test.
/// </summary>
public static class AssignmentDisplay
{
    /// <summary>
    /// The badge colour for an urgency label from AssignmentService.GetUrgencyLabel.
    /// </summary>
    public static Tone GetUrgencyTone(string? urgency) => urgency switch
    {
        "Overdue" => Tone.Danger,
        "Due Today" or "Due Soon" => Tone.Warning,
        "Completed" => Tone.Success,
        _ => Tone.Neutral
    };

    /// <summary>High priority stands out in red, Medium in amber, Low stays grey.</summary>
    public static Tone GetPriorityTone(Priority priority) => priority switch
    {
        Priority.High => Tone.Danger,
        Priority.Medium => Tone.Warning,
        _ => Tone.Neutral
    };

    /// <summary>
    /// The due day, for example "Fri 18 Dec". The year is added when it is not this year.
    /// </summary>
    public static string FormatDueDay(DateTime dueDate, DateTime today, IFormatProvider? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        string format = dueDate.Year == today.Year ? "ddd d MMM" : "d MMM yyyy";
        return dueDate.ToString(format, culture);
    }

    /// <summary>The due time, for example "23:59".</summary>
    public static string FormatDueTime(DateTime dueDate, IFormatProvider? culture = null)
    {
        return dueDate.ToString("HH:mm", culture ?? CultureInfo.CurrentCulture);
    }

    /// <summary>"No assignments", "1 assignment" or "8 assignments".</summary>
    public static string FormatCount(int count)
    {
        if (count <= 0) return "No assignments";
        return count == 1 ? "1 assignment" : $"{count} assignments";
    }

    /// <summary>"No deadlines", "1 deadline" or "3 deadlines", for a calendar day.</summary>
    public static string FormatDeadlineCount(int count)
    {
        if (count <= 0) return "No deadlines";
        return count == 1 ? "1 deadline" : $"{count} deadlines";
    }

    /// <summary>Subtask progress as a whole percentage, for example "50%".</summary>
    public static string FormatProgress(double percent)
    {
        if (!double.IsFinite(percent)) percent = 0;
        return $"{Math.Clamp(percent, 0, 100):0}%";
    }
}
