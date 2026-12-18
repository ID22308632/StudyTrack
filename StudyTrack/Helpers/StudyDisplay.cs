using System.Globalization;

namespace StudyTrack.Helpers;

/// <summary>
/// Short texts for the Study Timer page. Kept here, away from the form, so they can be tested.
/// </summary>
public static class StudyDisplay
{
    /// <summary>"45 min", "2 h" or "1 h 20 min".</summary>
    public static string FormatDuration(int minutes)
    {
        if (minutes < 60) return $"{Math.Max(0, minutes)} min";

        int hours = minutes / 60;
        int rest = minutes % 60;
        return rest == 0 ? $"{hours} h" : $"{hours} h {rest} min";
    }

    /// <summary>
    /// When a session started, relative to now: "Today 09:00", "Yesterday 19:30",
    /// "Mon 14:00" within the last week, otherwise "14 Dec 14:00".
    /// </summary>
    public static string FormatSessionTime(DateTime start, DateTime now, IFormatProvider? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        string time = start.ToString("HH:mm", culture);
        int daysAgo = (now.Date - start.Date).Days;

        return daysAgo switch
        {
            0 => "Today " + time,
            1 => "Yesterday " + time,
            > 1 and < 7 => start.ToString("ddd", culture) + " " + time,
            _ when start.Year == now.Year => start.ToString("d MMM", culture) + " " + time,
            _ => start.ToString("d MMM yyyy", culture) + " " + time
        };
    }

    /// <summary>The words under the countdown, for example "Focus · 25 min".</summary>
    public static string GetTimerCaption(PomodoroMode mode, int workMinutes, int breakMinutes)
    {
        return mode == PomodoroMode.Work
            ? $"Focus · {FormatDuration(workMinutes)}"
            : $"Break · {FormatDuration(breakMinutes)}";
    }
}
