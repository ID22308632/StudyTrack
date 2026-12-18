using StudyTrack.Data;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Summarizes assignments and study time using repository data.
/// </summary>
public class StatsService : IStatsService
{
    private readonly IAssignmentRepository assignmentRepository;
    private readonly ICourseRepository courseRepository;
    private readonly IStudySessionRepository studySessionRepository;

    public StatsService(
        IAssignmentRepository assignmentRepository,
        ICourseRepository courseRepository,
        IStudySessionRepository studySessionRepository)
    {
        this.assignmentRepository = assignmentRepository;
        this.courseRepository = courseRepository;
        this.studySessionRepository = studySessionRepository;
    }

    public int GetTotalTaskCount()
    {
        return assignmentRepository.GetAll().Count;
    }

    public int GetDueThisWeekCount()
    {
        return GetTasksDueThisWeek().Count;
    }

    public List<Assignment> GetPendingDeadlines(int count)
    {
        if (count < 0)
        {
            throw new ValidationException("The number of deadlines cannot be negative.");
        }

        // Keep overdue work visible on the dashboard until it is completed.
        return assignmentRepository.GetAll()
            .Where(assignment => assignment.Status != Status.Completed)
            .OrderBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.Id)
            .Take(count)
            .ToList();
    }

    public (int Completed, int Pending) GetCompletionCounts()
    {
        List<Assignment> assignments = assignmentRepository.GetAll();
        int completed = assignments.Count(assignment => assignment.Status == Status.Completed);
        return (completed, assignments.Count - completed);
    }

    public double GetCompletionRate()
    {
        List<Assignment> assignments = assignmentRepository.GetAll();
        if (assignments.Count == 0)
        {
            return 0;
        }

        int completedCount = assignments.Count(assignment => assignment.Status == Status.Completed);
        return completedCount * 100.0 / assignments.Count;
    }

    public Dictionary<int, int> GetTasksPerCourse()
    {
        List<Assignment> assignments = assignmentRepository.GetAll();
        Dictionary<int, int> tasksPerCourse = new Dictionary<int, int>();

        // Count all assignments, including completed ones, for every course.
        foreach (Course course in courseRepository.GetAll())
        {
            tasksPerCourse[course.Id] = assignments.Count(assignment => assignment.CourseId == course.Id);
        }

        return tasksPerCourse;
    }

    public Dictionary<int, int> GetCompletedTasksPerCourse()
    {
        List<Assignment> assignments = assignmentRepository.GetAll();
        Dictionary<int, int> completedTasksPerCourse = new Dictionary<int, int>();

        // Include every course so a card can display zero completed assignments.
        foreach (Course course in courseRepository.GetAll())
        {
            completedTasksPerCourse[course.Id] = assignments.Count(assignment =>
                assignment.CourseId == course.Id && assignment.Status == Status.Completed);
        }

        return completedTasksPerCourse;
    }

    public List<Assignment> GetTasksDueThisWeek()
    {
        DateTime today = DateTime.Today;
        int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
        DateTime weekStart = today.AddDays(-daysSinceMonday);
        DateTime nextWeekStart = weekStart.AddDays(7);

        return assignmentRepository.GetAll()
            .Where(assignment => assignment.Status != Status.Completed
                && assignment.DueDate.Date >= weekStart
                && assignment.DueDate.Date < nextWeekStart)
            .OrderBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.Id)
            .ToList();
    }

    public int GetOverdueCount()
    {
        DateTime today = DateTime.Today;

        // Use calendar days, matching AssignmentService's urgency labels.
        return assignmentRepository.GetAll().Count(assignment =>
            assignment.Status != Status.Completed && assignment.DueDate.Date < today);
    }

    public List<Assignment> GetNextDeadlines(int count)
    {
        if (count < 0)
        {
            throw new ValidationException("The number of deadlines cannot be negative.");
        }

        if (count == 0)
        {
            return new List<Assignment>();
        }

        DateTime today = DateTime.Today;
        return assignmentRepository.GetAll()
            .Where(assignment => assignment.Status != Status.Completed && assignment.DueDate.Date >= today)
            .OrderBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.Id)
            .Take(count)
            .ToList();
    }

    public Dictionary<int, int> GetStudyMinutesPerCourse()
    {
        List<StudySession> studySessions = studySessionRepository.GetAll();
        Dictionary<int, int> minutesPerCourse = new Dictionary<int, int>();

        foreach (Course course in courseRepository.GetAll())
        {
            minutesPerCourse[course.Id] = studySessions
                .Where(session => session.CourseId == course.Id)
                .Sum(session => session.DurationMinutes);
        }

        return minutesPerCourse;
    }

    public int GetStudyMinutesOn(DateTime day)
    {
        // Same rule as the Study Timer page: a session counts on the day it started,
        // and the next midnight is excluded so a session belongs to only one day.
        DateTime start = day.Date;
        DateTime end = start.AddDays(1);
        return studySessionRepository.GetAll()
            .Where(session => session.StartTime >= start && session.StartTime < end)
            .Sum(session => session.DurationMinutes);
    }
}
