using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Provides assignment and study-time statistics for the application.
/// </summary>
public interface IStatsService
{
    int GetTotalTaskCount();
    int GetDueThisWeekCount();

    // Earliest unfinished deadlines, including overdue assignments.
    List<Assignment> GetPendingDeadlines(int count);

    // Percentage of all assignments that are completed; zero when there are none.
    double GetCompletionRate();
    (int Completed, int Pending) GetCompletionCounts();

    // Keys are course IDs. Courses without assignments are included with zero.
    Dictionary<int, int> GetTasksPerCourse();

    // Keys are course IDs. Courses without completed assignments are included with zero.
    Dictionary<int, int> GetCompletedTasksPerCourse();

    // Unfinished assignments due in the current calendar week, Monday through Sunday.
    List<Assignment> GetTasksDueThisWeek();
    int GetOverdueCount();

    // Unfinished assignments due today or later, ordered by their deadline.
    List<Assignment> GetNextDeadlines(int count);

    // Keys are course IDs. Courses without study sessions are included with zero.
    Dictionary<int, int> GetStudyMinutesPerCourse();

    // Minutes of study, across all courses, for sessions that started on the given day.
    int GetStudyMinutesOn(DateTime day);
}
