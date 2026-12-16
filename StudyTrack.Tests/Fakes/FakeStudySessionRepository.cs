using StudyTrack.Data;
using StudyTrack.Models;

namespace StudyTrack.Tests.Fakes;

internal class FakeStudySessionRepository : IStudySessionRepository
{
    private readonly List<StudySession> sessions = new();
    private int nextId = 1;

    public Exception? AddFailure { get; set; }

    public int Add(StudySession studySession)
    {
        if (AddFailure != null) throw AddFailure;

        StudySession stored = Copy(studySession);
        stored.Id = nextId++;
        sessions.Add(stored);
        return stored.Id;
    }

    public void Update(StudySession studySession)
    {
        int index = sessions.FindIndex(session => session.Id == studySession.Id);
        if (index >= 0) sessions[index] = Copy(studySession);
    }

    public void Delete(int id) => sessions.RemoveAll(session => session.Id == id);

    public StudySession? GetById(int id)
    {
        StudySession? session = sessions.Find(item => item.Id == id);
        return session == null ? null : Copy(session);
    }

    public List<StudySession> GetAll() => sessions.Select(Copy).ToList();

    public List<StudySession> GetByCourse(int courseId) =>
        sessions.Where(session => session.CourseId == courseId).Select(Copy).ToList();

    public List<StudySession> GetBetween(DateTime startDate, DateTime endDate) =>
        sessions.Where(session => session.StartTime >= startDate && session.StartTime <= endDate)
            .Select(Copy).ToList();

    private static StudySession Copy(StudySession session) => new StudySession
    {
        Id = session.Id,
        CourseId = session.CourseId,
        StartTime = session.StartTime,
        DurationMinutes = session.DurationMinutes
    };
}
