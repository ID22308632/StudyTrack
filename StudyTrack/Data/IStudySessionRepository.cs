using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Database operations for recorded study sessions.
/// </summary>
public interface IStudySessionRepository
{
    int Add(StudySession studySession);
    void Update(StudySession studySession);
    void Delete(int id);

    // Returns null when the requested session does not exist.
    StudySession? GetById(int id);
    List<StudySession> GetAll();
    List<StudySession> GetByCourse(int courseId);

    // Both endpoints are included, using the supplied date and time values.
    List<StudySession> GetBetween(DateTime startDate, DateTime endDate);
}
