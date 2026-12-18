using System.Globalization;

namespace StudyTrack.Helpers;

/// <summary>How a deadline badge on the Dashboard is coloured.</summary>
public enum DueBadgeKind
{
    Late,
    Today,
    Soon,
    Later
}

/// <summary>
/// Turns dashboard numbers into the short phrases shown on the page.
/// Only formatting lives here; the numbers come from the services.
/// </summary>
public static class DashboardDisplay
{
    public static string GetGreeting(DateTime now)
    {
        if (now.Hour >= 5 && now.Hour < 12) return "Good morning";
        if (now.Hour >= 12 && now.Hour < 18) return "Good afternoon";
        return "Good evening";
    }

    /// <summary>"Friday 18 December · 2 deadlines this week".</summary>
    public static string GetDateSummary(DateTime today, int dueThisWeek, IFormatProvider? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        string week = dueThisWeek switch
        {
            0 => "nothing due this week",
            1 => "1 deadline this week",
            _ => $"{dueThisWeek} deadlines this week"
        };
        return today.ToString("dddd d MMMM", culture) + " · " + week;
    }

    /// <summary>
    /// The badge on a deadline row: "3 days late", "Today", "Tomorrow" or a short date.
    /// </summary>
    public static (string Text, DueBadgeKind Kind) GetDueBadge(int daysUntilDue, DateTime dueDate,
        IFormatProvider? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        if (daysUntilDue < 0)
        {
            int late = -daysUntilDue;
            return (late == 1 ? "1 day late" : $"{late} days late", DueBadgeKind.Late);
        }

        if (daysUntilDue == 0) return ("Today", DueBadgeKind.Today);
        if (daysUntilDue == 1) return ("Tomorrow", DueBadgeKind.Soon);

        // Within three days matches the "Due Soon" urgency used elsewhere in the app.
        DueBadgeKind kind = daysUntilDue <= 3 ? DueBadgeKind.Soon : DueBadgeKind.Later;
        return (dueDate.ToString("ddd d MMM", culture), kind);
    }

    /// <summary>The badge colour for a deadline: red when late, amber when close, grey otherwise.</summary>
    public static Tone GetBadgeTone(DueBadgeKind kind) => kind switch
    {
        DueBadgeKind.Late => Tone.Danger,
        DueBadgeKind.Today or DueBadgeKind.Soon => Tone.Warning,
        _ => Tone.Neutral
    };

    /// <summary>The large number and caption on the "Next up" card.</summary>
    public static (string Value, string Caption) GetDaysLeft(int daysUntilDue, DateTime dueDate,
        IFormatProvider? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        if (daysUntilDue < 0)
        {
            int late = -daysUntilDue;
            return (late.ToString(culture), late == 1 ? "day late" : "days late");
        }

        if (daysUntilDue == 0) return ("Today", "due at " + dueDate.ToString("HH:mm", culture));
        return (daysUntilDue.ToString(culture), daysUntilDue == 1 ? "day left" : "days left");
    }

    public static string FormatStudyToday(int minutes)
    {
        if (minutes <= 0) return "No study yet today";
        int hours = minutes / 60;
        int rest = minutes % 60;
        string duration = hours == 0 ? $"{rest} min" : rest == 0 ? $"{hours} h" : $"{hours} h {rest} min";
        return duration + " studied today";
    }

    public static string FormatSubtasks(int done, int total)
    {
        if (total <= 0) return "No subtasks";
        return $"{done} of {total} subtasks done";
    }

    /// <summary>The two lines beside the completion donut.</summary>
    public static (string Main, string Detail) FormatCompletion(int completed, int pending)
    {
        int total = completed + pending;
        if (total == 0) return ("No tasks yet", "Add an assignment to get started");
        return ($"{completed} of {total} done", pending == 1 ? "1 still pending" : $"{pending} still pending");
    }
}
