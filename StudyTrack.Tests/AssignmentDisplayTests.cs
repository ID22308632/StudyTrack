using System.Globalization;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Tests;

public class AssignmentDisplayTests
{
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-GB");

    [Theory]
    [InlineData("Overdue", Tone.Danger)]
    [InlineData("Due Today", Tone.Warning)]
    [InlineData("Due Soon", Tone.Warning)]
    [InlineData("Completed", Tone.Success)]
    [InlineData("Upcoming", Tone.Neutral)]
    [InlineData(null, Tone.Neutral)]
    public void UrgencyTone_MatchesTheLabel(string? urgency, Tone expected)
    {
        Assert.Equal(expected, AssignmentDisplay.GetUrgencyTone(urgency));
    }

    [Theory]
    [InlineData(Priority.High, Tone.Danger)]
    [InlineData(Priority.Medium, Tone.Warning)]
    [InlineData(Priority.Low, Tone.Neutral)]
    public void PriorityTone_MakesHighPriorityStandOut(Priority priority, Tone expected)
    {
        Assert.Equal(expected, AssignmentDisplay.GetPriorityTone(priority));
    }

    [Fact]
    public void DueDay_ShowsWeekdayThisYearAndYearOtherwise()
    {
        DateTime today = new DateTime(2026, 12, 18);

        Assert.Equal("Fri 18 Dec", AssignmentDisplay.FormatDueDay(new DateTime(2026, 12, 18, 23, 59, 0), today, English));
        Assert.Equal("5 Jan 2027", AssignmentDisplay.FormatDueDay(new DateTime(2027, 1, 5, 9, 0, 0), today, English));
    }

    [Fact]
    public void DueTime_UsesTwentyFourHourClock()
    {
        Assert.Equal("23:09", AssignmentDisplay.FormatDueTime(new DateTime(2026, 12, 18, 23, 9, 0), English));
        Assert.Equal("08:00", AssignmentDisplay.FormatDueTime(new DateTime(2026, 12, 18, 8, 0, 0), English));
    }

    [Theory]
    [InlineData(0, "No assignments")]
    [InlineData(1, "1 assignment")]
    [InlineData(8, "8 assignments")]
    public void Count_UsesSingularAndPlural(int count, string expected)
    {
        Assert.Equal(expected, AssignmentDisplay.FormatCount(count));
    }

    [Theory]
    [InlineData(0, "No deadlines")]
    [InlineData(1, "1 deadline")]
    [InlineData(3, "3 deadlines")]
    public void DeadlineCount_UsesSingularAndPlural(int count, string expected)
    {
        Assert.Equal(expected, AssignmentDisplay.FormatDeadlineCount(count));
    }

    [Theory]
    [InlineData(0, "0%")]
    [InlineData(49.6, "50%")]
    [InlineData(100, "100%")]
    [InlineData(150, "100%")]
    [InlineData(double.NaN, "0%")]
    public void Progress_IsAWholeClampedPercentage(double percent, string expected)
    {
        Assert.Equal(expected, AssignmentDisplay.FormatProgress(percent));
    }
}
