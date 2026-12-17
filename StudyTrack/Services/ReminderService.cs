using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Finds upcoming deadlines and remembers which assignments were reminded this session.
/// </summary>
public class ReminderService : IReminderService
{
    private readonly IAssignmentService assignmentService;
    private readonly ISettingsService settingsService;
    // Keep only the last notified deadline per assignment. Returning to an older
    // deadline is eligible again once a different deadline has been notified.
    private readonly Dictionary<int, DateTime> lastRemindedDeadline = new();
    // The same idea for the "due now" alert, kept separately so an early reminder
    // does not stop the alert at the due time (and the other way round).
    private readonly Dictionary<int, DateTime> lastDueAlertDeadline = new();

    /// <summary>
    /// How long after its due time an assignment can still get its "due now" alert.
    /// </summary>
    public static readonly TimeSpan DueAlertGracePeriod = TimeSpan.FromMinutes(2);

    public ReminderService(IAssignmentService assignmentService, ISettingsService settingsService)
    {
        this.assignmentService = assignmentService ?? throw new ArgumentNullException(nameof(assignmentService));
        this.settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
    }

    public List<Assignment> GetPendingReminders(DateTime now)
    {
        try
        {
            AppSettings settings = settingsService.Load();
            if (!settings.RemindersEnabled) return new List<Assignment>();

            // Avoid overflowing DateTime if the caller supplies a date near its maximum.
            DateTime end = now > DateTime.MaxValue.AddHours(-settings.ReminderHoursBefore)
                ? DateTime.MaxValue : now.AddHours(settings.ReminderHoursBefore);
            return assignmentService.GetDueBetween(now, end)
                .Where(assignment => assignment.Status != Status.Completed)
                .Where(assignment => !lastRemindedDeadline.TryGetValue(assignment.Id, out DateTime deadline)
                    || deadline != assignment.DueDate)
                .OrderBy(assignment => assignment.DueDate)
                .ThenBy(assignment => assignment.Id)
                .ToList();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Could not check deadline reminders. Please try again.", exception);
        }
    }

    public List<Assignment> RevalidateQueuedReminders(List<Assignment> queued, DateTime now)
    {
        // Use fresh settings and assignment details. New or rescheduled deadlines
        // belong to the next timer cycle, even if they are already eligible.
        var queuedDeadlines = queued.Select(item => (item.Id, item.DueDate)).ToHashSet();
        return GetPendingReminders(now)
            .Where(item => queuedDeadlines.Contains((item.Id, item.DueDate)))
            .ToList();
    }

    public void MarkReminded(int assignmentId, DateTime dueDate)
    {
        lastRemindedDeadline[assignmentId] = dueDate;
    }

    public List<Assignment> GetDueNowAlerts(DateTime now)
    {
        try
        {
            AppSettings settings = settingsService.Load();
            if (!settings.RemindersEnabled) return new List<Assignment>();

            // Only deadlines that passed a moment ago count as "due now". The short grace
            // period covers a late or skipped timer tick, but starting the app hours after
            // a deadline does not raise an alert for it (that task is simply overdue).
            DateTime start = now < DateTime.MinValue.Add(DueAlertGracePeriod)
                ? DateTime.MinValue : now - DueAlertGracePeriod;
            return assignmentService.GetDueBetween(start, now)
                .Where(assignment => assignment.Status != Status.Completed)
                .Where(assignment => !lastDueAlertDeadline.TryGetValue(assignment.Id, out DateTime deadline)
                    || deadline != assignment.DueDate)
                .OrderBy(assignment => assignment.DueDate)
                .ThenBy(assignment => assignment.Id)
                .ToList();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Could not check due assignments. Please try again.", exception);
        }
    }

    public List<Assignment> RevalidateQueuedDueAlerts(List<Assignment> queued, DateTime now)
    {
        // Same idea as RevalidateQueuedReminders: drop items that were completed,
        // deleted or rescheduled while earlier alerts were being shown.
        var queuedDeadlines = queued.Select(item => (item.Id, item.DueDate)).ToHashSet();
        return GetDueNowAlerts(now)
            .Where(item => queuedDeadlines.Contains((item.Id, item.DueDate)))
            .ToList();
    }

    public void MarkDueAlerted(int assignmentId, DateTime dueDate)
    {
        lastDueAlertDeadline[assignmentId] = dueDate;
    }
}
