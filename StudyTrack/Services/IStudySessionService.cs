using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Records completed study sessions and reports study time by course.
/// </summary>
public interface IStudySessionService
{
    int SaveSession(int courseId, DateTime startTime, int durationMinutes);
    List<StudySession> GetRecentSessions(int count);
    int GetMinutesToday(int courseId);
    int GetMinutesThisWeek(int courseId);
}
