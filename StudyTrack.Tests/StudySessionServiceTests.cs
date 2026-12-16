using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class StudySessionServiceTests
{
    private readonly FakeCourseRepository courses = new();
    private readonly FakeStudySessionRepository sessions = new();
    private readonly StudySessionService service;
    private readonly int courseId;
    private static readonly DateTime Start = new DateTime(2025, 12, 31, 23, 45, 0).AddTicks(123);

    public StudySessionServiceTests()
    {
        service = new StudySessionService(sessions, courses);
        courseId = AddCourse();
    }

    private int AddCourse() => courses.Add(new Course { Name = "Databases", Code = "DB" });

    // Seed the fake directly so read tests do not depend on SaveSession.
    private int AddSession(int course, DateTime start, int minutes) =>
        sessions.Add(new StudySession { CourseId = course, StartTime = start, DurationMinutes = minutes });

    // As in the statistics tests, retry with fresh sessions only if midnight intervened.
    private void CheckToday(Action<DateTime> check)
    {
        DateTime today = DateTime.Today;
        try
        {
            check(today);
        }
        catch (Xunit.Sdk.XunitException) when (DateTime.Today != today)
        {
            foreach (var session in sessions.GetAll())
                sessions.Delete(session.Id);

            check(DateTime.Today);
        }
    }

    // Saving and validation

    [Fact]
    public void Constructor_RejectsMissingRepositories()
    {
        Assert.Throws<ArgumentNullException>(() => new StudySessionService(null!, courses));
        Assert.Throws<ArgumentNullException>(() => new StudySessionService(sessions, null!));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(25)]
    [InlineData(600)]
    public void SaveSession_ReturnsGeneratedIdAndPreservesDetails(int minutes)
    {
        int other = AddCourse();
        int existing = AddSession(courseId, Start, 10);

        int id = service.SaveSession(other, Start, minutes);

        Assert.NotEqual(existing, id);
        var saved = sessions.GetById(id);
        Assert.NotNull(saved);
        Assert.Equal(other, saved.CourseId);
        Assert.Equal(Start, saved.StartTime);
        Assert.Equal(minutes, saved.DurationMinutes);
        Assert.Equal(10, sessions.GetById(existing)!.DurationMinutes);
        Assert.Equal(2, sessions.GetAll().Count);
    }

    [Fact]
    public void SaveSession_MultipleSavesKeepIndependentRecordsAcrossCourses()
    {
        int other = AddCourse();

        int first = service.SaveSession(courseId, Start, 15);
        int second = service.SaveSession(other, Start.AddHours(1), 30);
        int third = service.SaveSession(courseId, Start.AddHours(2), 45);

        Assert.Equal(3, sessions.GetAll().Count);
        Assert.Equal(15, sessions.GetById(first)!.DurationMinutes);
        Assert.Equal(second, Assert.Single(sessions.GetByCourse(other)).Id);
        Assert.Equal(Start.AddHours(2), sessions.GetById(third)!.StartTime);
        Assert.Equal(2, sessions.GetByCourse(courseId).Count);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(601)]
    [InlineData(int.MaxValue)]
    public void SaveSession_InvalidDurationRejectedBeforeInsert(int minutes)
    {
        // An attempted insert would throw a different exception.
        sessions.AddFailure = new InvalidOperationException();

        var error = Assert.Throws<ValidationException>(() => service.SaveSession(courseId, Start, minutes));

        Assert.Equal("Study time must be between 1 and 600 minutes.", error.Message);
        Assert.Empty(sessions.GetAll());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(999)]
    public void SaveSession_UnknownCourseRejectedBeforeInsert(int missing)
    {
        sessions.AddFailure = new InvalidOperationException();

        var error = Assert.Throws<ValidationException>(() => service.SaveSession(missing, Start, 25));

        Assert.Equal("The selected course does not exist.", error.Message);
        Assert.Empty(sessions.GetAll());
    }

    [Fact]
    public void SaveSession_InsertFailurePropagatesWithoutChangingHistory()
    {
        int existing = AddSession(courseId, Start, 10);
        var failure = new InvalidOperationException("Insert failed");
        sessions.AddFailure = failure;

        var error = Assert.Throws<InvalidOperationException>(() => service.SaveSession(courseId, Start, 20));

        Assert.Same(failure, error);
        Assert.Equal(existing, Assert.Single(sessions.GetAll()).Id);
    }

    // History is shared across courses.

    [Fact]
    public void GetRecentSessions_EmptyHistoryReturnsEmptyList()
    {
        Assert.Empty(service.GetRecentSessions(20));
    }

    [Fact]
    public void GetRecentSessions_OneSessionReturnedWhenLimitIsLarger()
    {
        int id = AddSession(courseId, Start, 25);

        Assert.Equal(id, Assert.Single(service.GetRecentSessions(20)).Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(20)]
    public void GetRecentSessions_SortsAcrossCoursesByStartThenIdBeforeLimiting(int limit)
    {
        int other = AddCourse();
        int firstTie = AddSession(courseId, Start, 15);
        int newest = AddSession(other, Start.AddDays(1), 25);
        int secondTie = AddSession(other, Start, 35);
        int oldest = AddSession(courseId, Start.AddDays(-1), 45);
        int[] expected = limit switch
        {
            0 => Array.Empty<int>(),
            2 => new[] { newest, secondTie },
            _ => new[] { newest, secondTie, firstTie, oldest }
        };

        var history = service.GetRecentSessions(limit);

        Assert.Equal(expected, history.Select(session => session.Id));
    }

    [Fact]
    public void GetRecentSessions_NegativeLimitReportsValidationError()
    {
        var error = Assert.Throws<ValidationException>(() => service.GetRecentSessions(-1));

        Assert.Equal("The number of study sessions cannot be negative.", error.Message);
    }

    // Calendar totals use local start times and count the full duration once.

    [Fact]
    public void Totals_CourseWithoutSessionsAndUnknownIdBothReturnZero()
    {
        AddSession(courseId, DateTime.Today, 45);
        int empty = AddCourse();

        Assert.Equal(0, service.GetMinutesToday(empty));
        Assert.Equal(0, service.GetMinutesThisWeek(empty));
        Assert.Equal(0, service.GetMinutesToday(999));
        Assert.Equal(0, service.GetMinutesThisWeek(999));
    }

    [Fact]
    public void Totals_IdenticalCourseNamesAndCodesStillHaveIndependentMinutes()
    {
        int other = AddCourse();
        CheckToday(today =>
        {
            AddSession(courseId, today.AddHours(9), 15);
            AddSession(courseId, today.AddHours(10), 25);
            AddSession(other, today.AddHours(9), 60);

            Assert.Equal(40, service.GetMinutesToday(courseId));
            Assert.Equal(60, service.GetMinutesToday(other));
            Assert.Equal(40, service.GetMinutesThisWeek(courseId));
            Assert.Equal(60, service.GetMinutesThisWeek(other));
        });
    }

    [Fact]
    public void GetMinutesToday_IncludesMidnightAndLastTickButExcludesAdjacentDates()
    {
        CheckToday(today =>
        {
            DateTime tomorrow = today.AddDays(1);
            AddSession(courseId, today.AddTicks(-1), 10);
            AddSession(courseId, today, 20);
            AddSession(courseId, tomorrow.AddTicks(-1), 40);
            AddSession(courseId, tomorrow, 80);

            Assert.Equal(60, service.GetMinutesToday(courseId));
        });
    }

    [Fact]
    public void GetMinutesToday_OvernightSessionsCountOnlyOnTheirStartDate()
    {
        CheckToday(today =>
        {
            AddSession(courseId, today.AddMinutes(-10), 30);
            AddSession(courseId, today.AddDays(1).AddMinutes(-10), 45);

            Assert.Equal(45, service.GetMinutesToday(courseId));
        });
    }

    [Fact]
    public void GetMinutesThisWeek_IncludesMondayThroughSundayAndExcludesAdjacentWeeks()
    {
        CheckToday(today =>
        {
            DateTime monday = today;
            while (monday.DayOfWeek != DayOfWeek.Monday)
                monday = monday.AddDays(-1);

            DateTime nextMonday = monday.AddDays(7);
            AddSession(courseId, monday.AddTicks(-1), 5);
            AddSession(courseId, monday, 10);
            AddSession(courseId, monday.AddDays(3).AddMinutes(-5), 20);
            AddSession(courseId, nextMonday.AddTicks(-1), 40);
            AddSession(courseId, nextMonday, 80);

            Assert.Equal(70, service.GetMinutesThisWeek(courseId));
        });
    }

    [Fact]
    public void Totals_OnlyOutOfPeriodSessionsReturnZero()
    {
        CheckToday(today =>
        {
            AddSession(courseId, today.AddDays(-7), 15);
            AddSession(courseId, today.AddDays(7), 25);

            Assert.Equal(0, service.GetMinutesToday(courseId));
            Assert.Equal(0, service.GetMinutesThisWeek(courseId));
        });
    }

    // Characterize malformed stored data. SaveSession rejects these inputs.

    [Fact]
    public void Totals_InvalidStoredNegativeDurationReducesReportedMinutes()
    {
        CheckToday(today =>
        {
            AddSession(courseId, today, 25);
            AddSession(courseId, today, -10);

            Assert.Equal(15, service.GetMinutesToday(courseId));
            Assert.Equal(15, service.GetMinutesThisWeek(courseId));
        });
    }

    [Fact]
    public void Totals_StoredMinutesBeyondIntRangeThrowOverflowException()
    {
        CheckToday(today =>
        {
            AddSession(courseId, today, int.MaxValue);
            AddSession(courseId, today, 1);

            Assert.Throws<OverflowException>(() => service.GetMinutesToday(courseId));
            Assert.Throws<OverflowException>(() => service.GetMinutesThisWeek(courseId));
        });
    }
}
