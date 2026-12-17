using StudyTrack.Models;

namespace StudyTrack.Services;

public interface IReminderService
{
    List<Assignment> GetPendingReminders(DateTime now);
    List<Assignment> RevalidateQueuedReminders(List<Assignment> queued, DateTime now);

    // Record the deadline actually used in the notification request.
    void MarkReminded(int assignmentId, DateTime dueDate);

    // Unfinished assignments whose due time has just arrived (within the last two minutes)
    // and that have not had a "due now" alert for that deadline yet.
    List<Assignment> GetDueNowAlerts(DateTime now);
    List<Assignment> RevalidateQueuedDueAlerts(List<Assignment> queued, DateTime now);
    void MarkDueAlerted(int assignmentId, DateTime dueDate);
}
