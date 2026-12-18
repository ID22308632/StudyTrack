using System.Globalization;
using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class DashboardDisplayTests
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly DateTime Friday = new DateTime(2026, 12, 18, 21, 30, 0);

    [Theory]
    [InlineData(4, "Good evening")]
    [InlineData(5, "Good morning")]
    [InlineData(11, "Good morning")]
    [InlineData(12, "Good afternoon")]
    [InlineData(17, "Good afternoon")]
    [InlineData(18, "Good evening")]
    [InlineData(23, "Good evening")]
    public void Greeting_FollowsTheTimeOfDay(int hour, string expected)
    {
        Assert.Equal(expected, DashboardDisplay.GetGreeting(new DateTime(2026, 12, 18, hour, 0, 0)));
    }

    [Theory]
    [InlineData(0, "Friday 18 December · nothing due this week")]
    [InlineData(1, "Friday 18 December · 1 deadline this week")]
    [InlineData(2, "Friday 18 December · 2 deadlines this week")]
    public void DateSummary_CountsThisWeeksDeadlines(int count, string expected)
    {
        Assert.Equal(expected, DashboardDisplay.GetDateSummary(Friday, count, Invariant));
    }

    [Theory]
    [InlineData(-9, "9 days late", DueBadgeKind.Late)]
    [InlineData(-1, "1 day late", DueBadgeKind.Late)]
    [InlineData(0, "Today", DueBadgeKind.Today)]
    [InlineData(1, "Tomorrow", DueBadgeKind.Soon)]
    [InlineData(3, "Mon 21 Dec", DueBadgeKind.Soon)]
    [InlineData(4, "Mon 21 Dec", DueBadgeKind.Later)]
    public void DueBadge_ShowsLatenessOrTheDay(int days, string text, DueBadgeKind kind)
    {
        var badge = DashboardDisplay.GetDueBadge(days, new DateTime(2026, 12, 21, 23, 59, 0), Invariant);

        Assert.Equal(text, badge.Text);
        Assert.Equal(kind, badge.Kind);
    }

    [Theory]
    [InlineData(-2, "2", "days late")]
    [InlineData(-1, "1", "day late")]
    [InlineData(0, "Today", "due at 23:09")]
    [InlineData(1, "1", "day left")]
    [InlineData(3, "3", "days left")]
    public void DaysLeft_UsesSingularAndPlural(int days, string value, string caption)
    {
        var result = DashboardDisplay.GetDaysLeft(days, new DateTime(2026, 12, 18, 23, 9, 0), Invariant);

        Assert.Equal((value, caption), result);
    }

    [Theory]
    [InlineData(0, "No study yet today")]
    [InlineData(45, "45 min studied today")]
    [InlineData(60, "1 h studied today")]
    [InlineData(80, "1 h 20 min studied today")]
    public void StudyToday_IsShortAndReadable(int minutes, string expected)
    {
        Assert.Equal(expected, DashboardDisplay.FormatStudyToday(minutes));
    }

    [Fact]
    public void Subtasks_AndCompletion_HandleEmptyAndNormalCounts()
    {
        Assert.Equal("No subtasks", DashboardDisplay.FormatSubtasks(0, 0));
        Assert.Equal("1 of 2 subtasks done", DashboardDisplay.FormatSubtasks(1, 2));
        Assert.Equal(("No tasks yet", "Add an assignment to get started"), DashboardDisplay.FormatCompletion(0, 0));
        Assert.Equal(("1 of 6 done", "5 still pending"), DashboardDisplay.FormatCompletion(1, 5));
        Assert.Equal(("1 of 2 done", "1 still pending"), DashboardDisplay.FormatCompletion(1, 1));
    }

    // Service rules behind the dashboard

    [Fact]
    public void DaysUntilDue_CountsCalendarDays()
    {
        var courses = new FakeCourseRepository();
        var subTasks = new FakeSubTaskRepository();
        var service = new AssignmentService(new FakeAssignmentRepository(subTasks), courses, subTasks);
        Assignment Due(DateTime when) => new Assignment { DueDate = when };

        Assert.Equal(0, service.GetDaysUntilDue(Due(Friday.Date.AddHours(8)), Friday));
        Assert.Equal(1, service.GetDaysUntilDue(Due(Friday.Date.AddDays(1).AddMinutes(1)), Friday));
        Assert.Equal(-9, service.GetDaysUntilDue(Due(Friday.Date.AddDays(-9).AddHours(23)), Friday));
        Assert.Throws<ValidationException>(() => service.GetDaysUntilDue(null!, Friday));
    }

    [Fact]
    public void StudyMinutesOn_AddsAllCoursesForThatDayOnly()
    {
        var sessions = new FakeStudySessionRepository();
        var stats = new StatsService(new FakeAssignmentRepository(new FakeSubTaskRepository()),
            new FakeCourseRepository(), sessions);
        void Add(int course, DateTime start, int minutes) =>
            sessions.Add(new StudySession { CourseId = course, StartTime = start, DurationMinutes = minutes });

        Add(1, Friday.Date, 25);                       // exactly midnight counts
        Add(2, Friday.Date.AddHours(14), 20);          // another course counts too
        Add(1, Friday.Date.AddDays(1), 30);            // next midnight belongs to Saturday
        Add(1, Friday.Date.AddTicks(-1), 50);          // Thursday

        Assert.Equal(45, stats.GetStudyMinutesOn(Friday));
        Assert.Equal(0, stats.GetStudyMinutesOn(Friday.AddDays(5)));
    }

    [Theory]
    [InlineData(DueBadgeKind.Late, Tone.Danger)]
    [InlineData(DueBadgeKind.Today, Tone.Warning)]
    [InlineData(DueBadgeKind.Soon, Tone.Warning)]
    [InlineData(DueBadgeKind.Later, Tone.Neutral)]
    public void GetBadgeTone_MatchesHowUrgentTheDeadlineIs(DueBadgeKind kind, Tone expected)
    {
        Assert.Equal(expected, DashboardDisplay.GetBadgeTone(kind));
    }
}
