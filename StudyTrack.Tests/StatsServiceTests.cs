using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class StatsServiceTests
{
    private readonly FakeCourseRepository courses = new();
    private readonly FakeAssignmentRepository assignments = new(new FakeSubTaskRepository());
    private readonly FakeStudySessionRepository sessions = new();
    private readonly StatsService service;

    public StatsServiceTests()
    {
        service = new StatsService(assignments, courses, sessions);
    }

    private int AddCourse(string name = "Databases", string code = "DB") =>
        courses.Add(new Course { Name = name, Code = code });

    private int AddTask(int courseId, Status status, DateTime due = default) =>
        assignments.Add(new Assignment { CourseId = courseId, Status = status, DueDate = due });

    private void AddSession(int courseId, DateTime start, int minutes) =>
        sessions.Add(new StudySession { CourseId = courseId, StartTime = start, DurationMinutes = minutes });

    // StatsService reads the local date internally. Repeat with fresh tasks only
    // if midnight fell between arranging the deadlines and reading the results.
    private void CheckToday(Action<DateTime> check)
    {
        DateTime today = DateTime.Today;
        try
        {
            check(today);
        }
        catch (Xunit.Sdk.XunitException) when (DateTime.Today != today)
        {
            foreach (Assignment task in assignments.GetAll())
                assignments.Delete(task.Id);

            check(DateTime.Today);
        }
    }

    // Totals and percentages

    [Fact]
    public void EmptyRepositories_ReturnZeroTotalsAndFiniteZeroRate()
    {
        double rate = service.GetCompletionRate();

        Assert.Equal(0, service.GetTotalTaskCount());
        Assert.Equal((0, 0), service.GetCompletionCounts());
        Assert.True(double.IsFinite(rate));
        Assert.Equal(0, rate);
        Assert.Equal(0, service.GetOverdueCount());
        Assert.Equal(0, service.GetDueThisWeekCount());
    }

    [Theory]
    [InlineData(0, 2, 1, 0)]
    [InlineData(3, 0, 0, 100)]
    [InlineData(1, 0, 0, 100)]
    [InlineData(1, 1, 0, 50)]
    [InlineData(1, 1, 1, 33.33333333333333)]
    [InlineData(2, 0, 1, 66.66666666666667)]
    public void Completion_IncludesAllStatuses(int completed, int open, int inProgress, double expectedRate)
    {
        int course = AddCourse();
        for (int i = 0; i < completed; i++) AddTask(course, Status.Completed);
        for (int i = 0; i < open; i++) AddTask(course, Status.Open);
        for (int i = 0; i < inProgress; i++) AddTask(course, Status.InProgress);

        var counts = service.GetCompletionCounts();

        Assert.Equal(completed + open + inProgress, service.GetTotalTaskCount());
        Assert.Equal(completed, counts.Completed);
        Assert.Equal(open + inProgress, counts.Pending);
        Assert.Equal(expectedRate, service.GetCompletionRate(), 10);
    }

    [Fact]
    public void Completion_WeightsAssignmentsEquallyAcrossDifferentSizedCourses()
    {
        int first = AddCourse();
        int second = AddCourse("Networks", "NET");
        AddTask(first, Status.Completed);
        AddTask(second, Status.Open);
        AddTask(second, Status.InProgress);
        AddTask(second, Status.Open);

        Assert.Equal(4, service.GetTotalTaskCount());
        Assert.Equal((1, 3), service.GetCompletionCounts());
        Assert.Equal(25, service.GetCompletionRate());
    }

    // Calendar boundaries

    [Fact]
    public void DueThisWeek_WithoutAssignments_ReturnsEmptyList()
    {
        Assert.Empty(service.GetTasksDueThisWeek());
    }

    [Fact]
    public void DueThisWeek_IncludesMondayThroughSundayAndExcludesAdjacentWeeks()
    {
        int course = AddCourse();
        CheckToday(today =>
        {
            DateTime monday = today;
            while (monday.DayOfWeek != DayOfWeek.Monday)
                monday = monday.AddDays(-1);

            DateTime nextMonday = monday.AddDays(7);
            AddTask(course, Status.Open, monday.AddTicks(-1));
            AddTask(course, Status.Open, nextMonday);
            AddTask(course, Status.Completed, monday.AddDays(2));
            int sunday = AddTask(course, Status.InProgress, nextMonday.AddTicks(-1));
            // Monday remains in the list even when it is already overdue.
            int first = AddTask(course, Status.Open, monday);
            int second = AddTask(course, Status.InProgress, monday);
            assignments.ReverseReadOrder = true;

            var due = service.GetTasksDueThisWeek();

            Assert.Equal(new[] { first, second, sunday }, due.Select(task => task.Id));
            Assert.Equal(3, service.GetDueThisWeekCount());
        });
    }

    [Theory]
    [InlineData(-1, Status.Open, 1)]
    [InlineData(-1, Status.InProgress, 1)]
    [InlineData(-1, Status.Completed, 0)]
    [InlineData(0, Status.Open, 0)]
    [InlineData(1, Status.InProgress, 0)]
    public void Overdue_UsesCalendarDaysAndExcludesCompleted(int offset, Status status, int expected)
    {
        int course = AddCourse();
        CheckToday(today =>
        {
            AddTask(course, status, today.AddDays(offset));

            Assert.Equal(expected, service.GetOverdueCount());
        });
    }

    [Fact]
    public void Overdue_CountsOnlyUnfinishedTasksBeforeMidnightAcrossCourses()
    {
        int first = AddCourse();
        int second = AddCourse("Networks", "NET");
        CheckToday(today =>
        {
            AddTask(first, Status.Open, today.AddTicks(-1));
            AddTask(second, Status.InProgress, today.AddDays(-10));
            AddTask(first, Status.Completed, today.AddDays(-2));
            AddTask(second, Status.Open, today);
            AddTask(first, Status.InProgress, today.AddHours(1));
            AddTask(first, Status.Open, today.AddDays(1));

            Assert.Equal(2, service.GetOverdueCount());
        });
    }

    // Deadline lists

    [Fact]
    public void Deadlines_WithoutAssignments_ReturnEmptyLists()
    {
        Assert.Empty(service.GetPendingDeadlines(5));
        Assert.Empty(service.GetNextDeadlines(5));
    }

    [Fact]
    public void Deadlines_NegativeLimitThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => service.GetPendingDeadlines(-1));
        Assert.Throws<ValidationException>(() => service.GetNextDeadlines(-1));
    }

    [Fact]
    public void PendingIncludesOverdueWhileNextStartsAtMidnightToday()
    {
        int first = AddCourse();
        int second = AddCourse("Networks", "NET");
        CheckToday(today =>
        {
            int future = AddTask(first, Status.Open, today.AddDays(1));
            int midnight = AddTask(second, Status.InProgress, today);
            int overdue = AddTask(first, Status.Open, today.AddTicks(-1));
            AddTask(first, Status.Completed, today.AddDays(-1));
            AddTask(second, Status.Completed, today.AddHours(1));
            AddTask(first, Status.Completed, today.AddDays(2));

            var pending = service.GetPendingDeadlines(5);
            var next = service.GetNextDeadlines(5);

            Assert.Equal(new[] { overdue, midnight, future }, pending.Select(task => task.Id));
            Assert.Equal(new[] { midnight, future }, next.Select(task => task.Id));
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    public void Deadlines_FilterAndSortByTimeThenIdBeforeLimiting(int limit)
    {
        int first = AddCourse();
        int second = AddCourse("Networks", "NET");
        CheckToday(today =>
        {
            AddTask(first, Status.Completed, today);
            int last = AddTask(second, Status.Open, today.AddHours(18));
            int earlierId = AddTask(first, Status.InProgress, today.AddHours(9));
            int laterId = AddTask(second, Status.Open, today.AddHours(9));
            assignments.ReverseReadOrder = true;
            int[] expected = limit switch
            {
                0 => Array.Empty<int>(),
                2 => new[] { earlierId, laterId },
                _ => new[] { earlierId, laterId, last }
            };

            var pending = service.GetPendingDeadlines(limit);
            var next = service.GetNextDeadlines(limit);

            Assert.Equal(expected, pending.Select(task => task.Id));
            Assert.Equal(expected, next.Select(task => task.Id));
        });
    }

    // Course summaries

    [Fact]
    public void WithoutCourses_AllCourseSummariesAreEmpty()
    {
        Assert.Empty(service.GetTasksPerCourse());
        Assert.Empty(service.GetCompletedTasksPerCourse());
        Assert.Empty(service.GetStudyMinutesPerCourse());
    }

    [Fact]
    public void CourseWithoutActivity_HasZeroEntriesInAllSummaries()
    {
        int course = AddCourse();

        Assert.Equal(0, service.GetTasksPerCourse()[course]);
        Assert.Equal(0, service.GetCompletedTasksPerCourse()[course]);
        Assert.Equal(0, service.GetStudyMinutesPerCourse()[course]);
    }

    [Fact]
    public void TaskSummaries_KeepMixedCompletedAndOpenCoursesSeparate()
    {
        int mixed = AddCourse();
        int finished = AddCourse("Networks", "NET");
        int unfinished = AddCourse("Algorithms", "ALG");
        int empty = AddCourse("Physics", "PHY");
        AddTask(mixed, Status.Completed);
        AddTask(mixed, Status.Open);
        AddTask(mixed, Status.InProgress);
        AddTask(finished, Status.Completed);
        AddTask(finished, Status.Completed);
        AddTask(unfinished, Status.Open);

        var totals = service.GetTasksPerCourse();
        var completed = service.GetCompletedTasksPerCourse();

        Assert.Equal(4, totals.Count);
        Assert.Equal(4, completed.Count);
        Assert.Equal((3, 1), (totals[mixed], completed[mixed]));
        Assert.Equal((2, 2), (totals[finished], completed[finished]));
        Assert.Equal((1, 0), (totals[unfinished], completed[unfinished]));
        Assert.Equal((0, 0), (totals[empty], completed[empty]));
    }

    [Theory]
    [InlineData("Databases", "ADV")]
    [InlineData("Networks", "DB")]
    [InlineData("Databases", "DB")]
    public void DuplicateNamesOrCodes_KeepStatisticsSeparateByCourseId(string name, string code)
    {
        int first = AddCourse("Databases", "DB");
        int second = AddCourse(name, code);
        AddTask(first, Status.Completed);
        AddTask(second, Status.Open);
        AddTask(second, Status.InProgress);
        AddSession(first, new DateTime(2025, 1, 1), 15);
        AddSession(second, new DateTime(2025, 1, 2), 45);

        var totals = service.GetTasksPerCourse();
        var completed = service.GetCompletedTasksPerCourse();
        var minutes = service.GetStudyMinutesPerCourse();

        Assert.Equal((1, 1, 15), (totals[first], completed[first], minutes[first]));
        Assert.Equal((2, 0, 45), (totals[second], completed[second], minutes[second]));
    }

    [Fact]
    public void StudyMinutes_SessionCrossingMidnightContributesItsFullDurationOnce()
    {
        int course = AddCourse();
        AddSession(course, new DateTime(2023, 12, 31, 23, 50, 0), 30);

        Assert.Equal(30, service.GetStudyMinutesPerCourse()[course]);
    }

    [Fact]
    public void StudyMinutes_SumsAllDatesForEachCourseIncludingCoursesWithoutSessions()
    {
        int first = AddCourse();
        int second = AddCourse("Networks", "NET");
        int empty = AddCourse("Physics", "PHY");
        DateTime today = DateTime.Today;
        AddSession(first, today.AddYears(-1), 60);
        AddSession(first, today.AddDays(-8), 25);
        AddSession(first, today, 10);
        AddSession(second, today, 40);

        var minutes = service.GetStudyMinutesPerCourse();

        Assert.Equal(3, minutes.Count);
        Assert.Equal(95, minutes[first]);
        Assert.Equal(40, minutes[second]);
        Assert.Equal(0, minutes[empty]);
    }
}
