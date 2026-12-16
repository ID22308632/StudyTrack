using StudyTrack.Data;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Validates study sessions and counts each session on the day it started.
/// </summary>
public class StudySessionService : IStudySessionService
{
    private readonly IStudySessionRepository sessionRepository;
    private readonly ICourseRepository courseRepository;

    public StudySessionService(IStudySessionRepository sessionRepository, ICourseRepository courseRepository)
    {
        this.sessionRepository = sessionRepository ?? throw new ArgumentNullException(nameof(sessionRepository));
        this.courseRepository = courseRepository ?? throw new ArgumentNullException(nameof(courseRepository));
    }

    public int SaveSession(int courseId, DateTime startTime, int durationMinutes)
    {
        if (durationMinutes < 1 || durationMinutes > 600)
        {
            throw new ValidationException("Study time must be between 1 and 600 minutes.");
        }

        if (courseRepository.GetById(courseId) is null)
        {
            throw new ValidationException("The selected course does not exist.");
        }

        return sessionRepository.Add(new StudySession
        {
            CourseId = courseId,
            StartTime = startTime,
            DurationMinutes = durationMinutes
        });
    }

    public List<StudySession> GetRecentSessions(int count)
    {
        if (count < 0)
        {
            throw new ValidationException("The number of study sessions cannot be negative.");
        }

        return sessionRepository.GetAll()
            .OrderByDescending(session => session.StartTime)
            .ThenByDescending(session => session.Id)
            .Take(count)
            .ToList();
    }

    public int GetMinutesToday(int courseId)
    {
        DateTime today = DateTime.Today;
        return GetMinutesBetween(courseId, today, today.AddDays(1));
    }

    public int GetMinutesThisWeek(int courseId)
    {
        DateTime today = DateTime.Today;
        int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
        DateTime monday = today.AddDays(-daysSinceMonday);
        return GetMinutesBetween(courseId, monday, monday.AddDays(7));
    }

    private int GetMinutesBetween(int courseId, DateTime start, DateTime end)
    {
        // Exclude the next midnight so a session belongs to only one day or week.
        return sessionRepository.GetByCourse(courseId)
            .Where(session => session.StartTime >= start && session.StartTime < end)
            .Sum(session => session.DurationMinutes);
    }
}
