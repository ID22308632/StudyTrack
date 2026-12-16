using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Finds upcoming deadlines and remembers which assignments were reminded this session.
/// </summary>
public class ReminderService : IReminderService
{
    private readonly IAssignmentService assignmentService;
    private readonly ISettingsService settingsService;
    private readonly HashSet<int> remindedIds = new HashSet<int>();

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
                .Where(assignment => assignment.Status != Status.Completed && !remindedIds.Contains(assignment.Id))
                .OrderBy(assignment => assignment.DueDate)
                .ThenBy(assignment => assignment.Id)
                .ToList();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Could not check deadline reminders. Please try again.", exception);
        }
    }

    public void MarkReminded(int assignmentId)
    {
        remindedIds.Add(assignmentId);
    }
}
