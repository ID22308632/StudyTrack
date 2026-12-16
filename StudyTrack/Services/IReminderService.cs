using StudyTrack.Models;

namespace StudyTrack.Services;

public interface IReminderService
{
    List<Assignment> GetPendingReminders(DateTime now);
    void MarkReminded(int assignmentId);
}
