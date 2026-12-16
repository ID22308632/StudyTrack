using StudyTrack.Models;

namespace StudyTrack.Services;

public interface IReminderService
{
    List<Assignment> GetPendingReminders(DateTime now);
    List<Assignment> RevalidateQueuedReminders(List<Assignment> queued, DateTime now);

    // Record the deadline actually used in the notification request.
    void MarkReminded(int assignmentId, DateTime dueDate);
}
